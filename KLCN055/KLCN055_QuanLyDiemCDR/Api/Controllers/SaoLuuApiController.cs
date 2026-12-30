using System;
using System.Configuration;
using System.Data.SqlClient;
using System.IO;
using System.Linq;
using System.Web.Http;
using KLCN055_QuanLyDiemCDR.Api.Security;
using KLCN055_QuanLyDiemCDR.Data;
using KLCN055_QuanLyDiemCDR.Repositories;

namespace KLCN055_QuanLyDiemCDR.Api.Controllers
{
    public class KhoiPhucRequest
    {
        public string DuongDan { get; set; }
        public string XacNhan { get; set; }
    }

    /// <summary>Sao lưu / khôi phục cho WinForms, chỉ Admin (như trang web Admin/SaoLuu).
    /// Cùng thư mục SaoLuu.ThuMuc với web; chỉ khôi phục file .bak nằm trong thư mục đó.</summary>
    [RoutePrefix("api/saoluu"), ApiAuthorize(Roles = "Admin")]
    public class SaoLuuApiController : ApiBaseController
    {
        private static string ThuMuc
        {
            get
            {
                var tm = ConfigurationManager.AppSettings["SaoLuu.ThuMuc"];
                return string.IsNullOrWhiteSpace(tm) ? @"C:\SaoLuu_QLDiemCDR\" : tm;
            }
        }

        private static string TenCSDL { get { return new SqlConnectionStringBuilder(DbHelper.ConnStr).InitialCatalog; } }

        private static string KetNoiMaster
        {
            get { return new SqlConnectionStringBuilder(DbHelper.ConnStr) { InitialCatalog = "master" }.ConnectionString; }
        }

        [HttpGet, Route("")]
        public IHttpActionResult DanhSach()
        {
            var ds = !Directory.Exists(ThuMuc) ? new object[0] : Directory.GetFiles(ThuMuc, "*.bak")
                .Select(f => new FileInfo(f))
                .OrderByDescending(f => f.LastWriteTime)
                .Select(f => (object)new
                {
                    DuongDan = f.FullName,
                    Ngay = f.LastWriteTime,
                    DungLuongMB = Math.Round(f.Length / 1048576m, 2),
                    CauTrucCu = false,
                    CauTrucKhongRo = true,   // web không lưu dấu cấu trúc CSDL theo từng bản sao lưu
                    Loai = f.Name.StartsWith(TenCSDL + "_TruocKhoiPhuc_", StringComparison.OrdinalIgnoreCase) ? "Trước khôi phục" : "Thủ công"
                }).ToArray();
            return Ok(new { tenCSDL = TenCSDL, danhSach = ds });
        }

        [HttpPost, Route("")]
        public IHttpActionResult SaoLuu()
        {
            return Ok(new { duongDan = TaoBan(""), canhBao = (string)null });
        }

        /// <summary>Ghi đè toàn bộ CSDL, không hoàn tác được: bắt gõ đúng tên CSDL và tự sao lưu bản hiện tại trước khi khôi phục.</summary>
        [HttpPost, Route("khoiphuc")]
        public IHttpActionResult KhoiPhuc(KhoiPhucRequest r)
        {
            if (r == null || !string.Equals((r.XacNhan ?? "").Trim(), TenCSDL, StringComparison.OrdinalIgnoreCase))
                throw new BusinessException("Gõ chưa đúng tên CSDL — khôi phục bị hủy để tránh ghi đè nhầm.");
            var duong = r.DuongDan == null ? null : Path.GetFullPath(r.DuongDan);
            var thuMuc = Path.GetFullPath(ThuMuc).TrimEnd('\\') + "\\";
            if (duong == null || !duong.StartsWith(thuMuc, StringComparison.OrdinalIgnoreCase)
                || !duong.EndsWith(".bak", StringComparison.OrdinalIgnoreCase) || !File.Exists(duong))
                throw new BusinessException("Không tìm thấy file sao lưu trong thư mục sao lưu của hệ thống.");

            string banAnToan = TaoBan("_TruocKhoiPhuc");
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
            return Ok(new { banAnToan });
        }

        private static string TaoBan(string hauTo)
        {
            Directory.CreateDirectory(ThuMuc);
            string duong = Path.Combine(ThuMuc, TenCSDL + hauTo + "_" + DateTime.Now.ToString("yyyyMMdd_HHmmss") + ".bak");
            using (var cn = new SqlConnection(KetNoiMaster))
            using (var cm = new SqlCommand("BACKUP DATABASE [" + TenCSDL + "] TO DISK=@d WITH COPY_ONLY, INIT", cn))
            {
                cm.CommandTimeout = 300;
                cm.Parameters.AddWithValue("@d", duong);
                cn.Open();
                cm.ExecuteNonQuery();
            }
            return duong;
        }

        private static void Exec(SqlConnection cn, string sql)
        {
            using (var cm = new SqlCommand(sql, cn)) cm.ExecuteNonQuery();
        }
    }
}
