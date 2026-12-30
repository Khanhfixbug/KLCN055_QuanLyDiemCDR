using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.IO;
using System.Linq;
using System.Web.Mvc;

namespace KLCN055_QuanLyDiemCDR.Areas.Admin.Controllers
{
    public class BanSaoLuuDto { public string TenFile { get; set; } public DateTime NgayTao { get; set; } public long DungLuong { get; set; } }

    /// <summary>Sao lưu / khôi phục CSDL — chức năng còn lại duy nhất của Admin ngoài quản lý tài khoản.
    /// File .bak nằm ở một thư mục cố định trên MÁY CHẠY SQL SERVER (khóa SaoLuu.ThuMuc trong Web.config),
    /// vì BACKUP/RESTORE DATABASE ghi/đọc đường dẫn phía máy chủ CSDL, không phải máy chạy IIS.</summary>
    public class SaoLuuController : AdminBaseController
    {
        private static string ThuMuc
        {
            get
            {
                var tm = ConfigurationManager.AppSettings["SaoLuu.ThuMuc"];
                return string.IsNullOrWhiteSpace(tm) ? @"C:\SaoLuu_QLDiemCDR\" : tm;
            }
        }

        private static string TenCSDL
        {
            get { return new SqlConnectionStringBuilder(KLCN055_QuanLyDiemCDR.Data.DbHelper.ConnStr).InitialCatalog; }
        }

        /// <summary>Chuỗi kết nối tới CSDL master trên cùng máy chủ — BACKUP/RESTORE phải chạy ngoài CSDL đang sao lưu.</summary>
        private static string KetNoiMaster
        {
            get
            {
                var b = new SqlConnectionStringBuilder(KLCN055_QuanLyDiemCDR.Data.DbHelper.ConnStr) { InitialCatalog = "master" };
                return b.ConnectionString;
            }
        }

        public ActionResult Index()
        {
            var ds = new System.Collections.Generic.List<BanSaoLuuDto>();
            try
            {
                if (Directory.Exists(ThuMuc))
                    foreach (var f in Directory.GetFiles(ThuMuc, "*.bak").OrderByDescending(f => System.IO.File.GetLastWriteTime(f)))
                    {
                        var fi = new FileInfo(f);
                        ds.Add(new BanSaoLuuDto { TenFile = fi.Name, NgayTao = fi.LastWriteTime, DungLuong = fi.Length });
                    }
            }
            catch (Exception ex) { TempData["Loi"] = "Không đọc được thư mục sao lưu: " + ex.Message; }
            ViewBag.ThuMuc = ThuMuc;
            ViewBag.TenCSDL = TenCSDL;
            return View(ds);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult SaoLuuNgay()
        {
            try
            {
                Directory.CreateDirectory(ThuMuc);
                string ten = TenCSDL + "_" + DateTime.Now.ToString("yyyyMMdd_HHmmss") + ".bak";
                string duong = Path.Combine(ThuMuc, ten);
                using (var cn = new SqlConnection(KetNoiMaster))
                using (var cm = new SqlCommand("BACKUP DATABASE [" + TenCSDL + "] TO DISK=@d WITH COPY_ONLY, INIT", cn))
                {
                    cm.CommandTimeout = 300;
                    cm.Parameters.AddWithValue("@d", duong);
                    cn.Open();
                    cm.ExecuteNonQuery();
                }
                TempData["ThongBao"] = "Đã sao lưu: " + ten;
            }
            catch (Exception ex) { TempData["Loi"] = "Sao lưu thất bại: " + ex.Message; }
            return RedirectToAction("Index");
        }

        /// <summary>Khôi phục: ghi đè toàn bộ CSDL hiện tại bằng bản đã chọn — không thể hoàn tác.
        /// Admin phải gõ đúng tên CSDL để xác nhận (bắt buộc ở tầng controller, không chỉ ở giao diện).</summary>
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult KhoiPhuc(string TenFile, string XacNhanTenCSDL)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(TenFile) || TenFile.Contains("\\") || TenFile.Contains("/") || !TenFile.EndsWith(".bak"))
                    throw new KLCN055_QuanLyDiemCDR.Repositories.BusinessException("Tên file sao lưu không hợp lệ.");
                string duong = Path.Combine(ThuMuc, TenFile);
                if (!System.IO.File.Exists(duong))
                    throw new KLCN055_QuanLyDiemCDR.Repositories.BusinessException("Không tìm thấy file sao lưu.");
                if (!string.Equals((XacNhanTenCSDL ?? "").Trim(), TenCSDL, StringComparison.OrdinalIgnoreCase))
                    throw new KLCN055_QuanLyDiemCDR.Repositories.BusinessException("Gõ chưa đúng tên CSDL — khôi phục bị hủy để tránh ghi đè nhầm.");

                using (var cn = new SqlConnection(KetNoiMaster))
                {
                    cn.Open();
                    Exec(cn, "ALTER DATABASE [" + TenCSDL + "] SET SINGLE_USER WITH ROLLBACK IMMEDIATE");
                    try
                    {
                        using (var cm = new SqlCommand("RESTORE DATABASE [" + TenCSDL + "] FROM DISK=@d WITH REPLACE", cn))
                        {
                            cm.CommandTimeout = 600;
                            cm.Parameters.AddWithValue("@d", duong);
                            cm.ExecuteNonQuery();
                        }
                    }
                    finally { Exec(cn, "ALTER DATABASE [" + TenCSDL + "] SET MULTI_USER"); }
                }
                Session.Clear(); // CSDL vừa bị ghi đè — buộc đăng nhập lại cho chắc
                TempData["ThongBao"] = "Đã khôi phục CSDL từ " + TenFile + ". Vui lòng đăng nhập lại.";
                return RedirectToAction("DangNhap", "Account", new { area = "" });
            }
            catch (Exception ex)
            {
                TempData["Loi"] = "Khôi phục thất bại: " + ex.Message;
                return RedirectToAction("Index");
            }
        }

        private static void Exec(SqlConnection cn, string sql)
        {
            using (var cm = new SqlCommand(sql, cn)) cm.ExecuteNonQuery();
        }
    }
}
