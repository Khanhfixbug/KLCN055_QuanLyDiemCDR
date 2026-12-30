using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web.Mvc;
using KLCN055_QuanLyDiemCDR.Data;
using KLCN055_QuanLyDiemCDR.Helpers;

namespace KLCN055_QuanLyDiemCDR.Areas.Admin.Controllers
{
    public class TaiKhoanDto
    {
        public int NguoiDungId { get; set; }
        public string TaiKhoan { get; set; }
        public string HoTen { get; set; }
        public string Email { get; set; }
        public string TenVaiTro { get; set; }
        public int? KhoaId { get; set; }
        public string MaKhoa { get; set; }
        public string TenKhoa { get; set; }
        public bool TrangThai { get; set; }
        public string VaiTroPhu { get; set; }
    }

    public class VaiTroDto { public int VaiTroId { get; set; } public string TenVaiTro { get; set; } public string MoTa { get; set; } }
    public class KhoaDto2 { public int KhoaId { get; set; } public string MaKhoa { get; set; } public string TenKhoa { get; set; } }

    /// <summary>Quản lý tài khoản: thêm/sửa, gán vai trò phụ, khóa/mở khóa, đặt lại mật khẩu — một trong hai chức năng duy nhất của Admin.</summary>
    public class TaiKhoanController : AdminBaseController
    {
        private List<TaiKhoanDto> LayDanhSach(string tuKhoa)
        {
            var kq = new List<TaiKhoanDto>();
            foreach (DataRow r in DbHelper.Proc("sp_Admin_DanhSachTaiKhoan",
                new SqlParameter("@NguoiDungIdThucHien", NguoiDungId), new SqlParameter("@TuKhoa", DbHelper.O(tuKhoa))).Rows)
                kq.Add(new TaiKhoanDto
                {
                    NguoiDungId = Convert.ToInt32(r["NguoiDungId"]),
                    TaiKhoan = DbHelper.S(r["TaiKhoan"]),
                    HoTen = DbHelper.S(r["HoTen"]),
                    Email = DbHelper.S(r["Email"]),
                    TenVaiTro = DbHelper.S(r["TenVaiTro"]),
                    KhoaId = DbHelper.I(r["KhoaId"]),
                    MaKhoa = DbHelper.S(r["MaKhoa"]),
                    TenKhoa = DbHelper.S(r["TenKhoa"]),
                    TrangThai = DbHelper.B(r["TrangThai"]),
                    VaiTroPhu = DbHelper.S(r["VaiTroPhu"])
                });
            return kq;
        }

        private List<VaiTroDto> LayDanhSachVaiTro()
        {
            var kq = new List<VaiTroDto>();
            foreach (DataRow r in DbHelper.Proc("sp_DanhSachVaiTro").Rows)
                kq.Add(new VaiTroDto { VaiTroId = Convert.ToInt32(r["VaiTroId"]), TenVaiTro = DbHelper.S(r["TenVaiTro"]), MoTa = DbHelper.S(r["MoTa"]) });
            return kq;
        }

        private List<KhoaDto2> LayDanhSachKhoa()
        {
            var kq = new List<KhoaDto2>();
            foreach (DataRow r in DbHelper.Sql("SELECT KhoaId, MaKhoa, TenKhoa FROM Khoa ORDER BY MaKhoa").Rows)
                kq.Add(new KhoaDto2 { KhoaId = Convert.ToInt32(r["KhoaId"]), MaKhoa = DbHelper.S(r["MaKhoa"]), TenKhoa = DbHelper.S(r["TenKhoa"]) });
            return kq;
        }

        public ActionResult Index(string tuKhoa)
        {
            ViewBag.TuKhoa = tuKhoa;
            ViewBag.DsVaiTro = LayDanhSachVaiTro();
            ViewBag.DsKhoa = LayDanhSachKhoa();
            return View(LayDanhSach(tuKhoa));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Them(string TaiKhoan, string MatKhau, string HoTen, string Email, int VaiTroId, int? KhoaId)
        {
            try
            {
                DbHelper.Proc("sp_Admin_ThemTaiKhoan",
                    new SqlParameter("@NguoiDungIdThucHien", NguoiDungId),
                    new SqlParameter("@TaiKhoan", TaiKhoan),
                    new SqlParameter("@MatKhauHash", MatKhauHelper.Bam(MatKhau)),
                    new SqlParameter("@HoTen", HoTen),
                    new SqlParameter("@Email", DbHelper.O(Email)),
                    new SqlParameter("@VaiTroId", VaiTroId),
                    new SqlParameter("@KhoaId", DbHelper.O(KhoaId)));
                TempData["ThongBao"] = "Đã thêm tài khoản " + TaiKhoan + ".";
            }
            catch (Exception ex) { TempData["Loi"] = ex.Message; }
            return RedirectToAction("Index");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Sua(int NguoiDungId, string HoTen, string Email, int VaiTroId, int? KhoaId, int[] VaiTroPhuId)
        {
            try
            {
                DbHelper.Proc("sp_Admin_SuaTaiKhoan",
                    new SqlParameter("@NguoiDungIdThucHien", this.NguoiDungId),
                    new SqlParameter("@NguoiDungId", NguoiDungId),
                    new SqlParameter("@HoTen", HoTen),
                    new SqlParameter("@Email", DbHelper.O(Email)),
                    new SqlParameter("@VaiTroId", VaiTroId),
                    new SqlParameter("@KhoaId", DbHelper.O(KhoaId)));
                string csv = VaiTroPhuId == null ? "" : string.Join(",", VaiTroPhuId);
                DbHelper.Proc("sp_Admin_DatVaiTroPhu",
                    new SqlParameter("@NguoiDungIdThucHien", this.NguoiDungId),
                    new SqlParameter("@NguoiDungId", NguoiDungId),
                    new SqlParameter("@DanhSachVaiTroId", DbHelper.O(csv == "" ? null : csv)));
                TempData["ThongBao"] = "Đã cập nhật tài khoản.";
            }
            catch (Exception ex) { TempData["Loi"] = ex.Message; }
            return RedirectToAction("Index");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult KhoaMoTaiKhoan(int NguoiDungId, bool TrangThai)
        {
            try
            {
                DbHelper.Proc("sp_Admin_KhoaMoTaiKhoan",
                    new SqlParameter("@NguoiDungIdThucHien", this.NguoiDungId),
                    new SqlParameter("@NguoiDungId", NguoiDungId),
                    new SqlParameter("@TrangThai", TrangThai));
                TempData["ThongBao"] = TrangThai ? "Đã mở khóa tài khoản." : "Đã khóa tài khoản.";
            }
            catch (Exception ex) { TempData["Loi"] = ex.Message; }
            return RedirectToAction("Index");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult DatLaiMatKhau(int NguoiDungId, string MatKhauMoi)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(MatKhauMoi) || MatKhauMoi.Length < 6)
                    throw new KLCN055_QuanLyDiemCDR.Repositories.BusinessException("Mật khẩu mới phải có ít nhất 6 ký tự.");
                DbHelper.Proc("sp_Admin_DatLaiMatKhau",
                    new SqlParameter("@NguoiDungIdThucHien", this.NguoiDungId),
                    new SqlParameter("@NguoiDungId", NguoiDungId),
                    new SqlParameter("@MatKhauHashMoi", MatKhauHelper.Bam(MatKhauMoi)));
                TempData["ThongBao"] = "Đã đặt lại mật khẩu.";
            }
            catch (Exception ex) { TempData["Loi"] = ex.Message; }
            return RedirectToAction("Index");
        }
    }
}
