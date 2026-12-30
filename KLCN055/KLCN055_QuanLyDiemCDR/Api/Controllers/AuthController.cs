using System;
using System.Data;
using System.Data.SqlClient;
using System.Net;
using System.Web.Http;
using KLCN055_QuanLyDiemCDR.Api.Security;
using KLCN055_QuanLyDiemCDR.Data;
using KLCN055_QuanLyDiemCDR.Helpers;

namespace KLCN055_QuanLyDiemCDR.Api.Controllers
{
    public class DangNhapRequest
    {
        public string TaiKhoan { get; set; }
        public string MatKhau { get; set; }
        public string MaKhoa { get; set; }
    }

    public class DoiMatKhauRequest
    {
        public string MatKhauHienTai { get; set; }
        public string MatKhauMoi { get; set; }
    }

    [RoutePrefix("api/auth")]
    public class AuthController : ApiBaseController
    {
        private const string SaiThongTin = "Sai tài khoản hoặc mật khẩu.";

        /// <summary>Đăng nhập giống web (MatKhauHelper.DangNhap: PBKDF2, nâng cấp hash cũ, sp_DangNhap khóa khi sai nhiều lần).
        /// batBuocDoiMatKhau = true: desktop phải bắt đổi mật khẩu trước khi mở chức năng khác.</summary>
        [HttpPost, Route("dangnhap"), AllowAnonymous]
        public IHttpActionResult DangNhap(DangNhapRequest req)
        {
            if (req == null || string.IsNullOrWhiteSpace(req.TaiKhoan) || string.IsNullOrEmpty(req.MatKhau))
                return Loi(HttpStatusCode.BadRequest, "Vui lòng nhập đầy đủ tài khoản và mật khẩu.");

            // sp_DangNhap THROW (>= 50000) khi bị khóa / sai khoa -> ApiExceptionFilter đổi thành 400 kèm thông điệp.
            bool batBuocDoi;
            var dt = MatKhauHelper.DangNhap(req.TaiKhoan, req.MatKhau, req.MaKhoa, out batBuocDoi);
            if (dt.Rows.Count == 0) return Loi(HttpStatusCode.BadRequest, SaiThongTin);

            var r = dt.Rows[0];
            int id = Convert.ToInt32(r["NguoiDungId"]);
            string vaiTro = (DbHelper.S(r["TenVaiTro"]) ?? "").Trim();
            int? khoaId = DbHelper.I(r["KhoaId"]);
            return Ok(new
            {
                token = TokenService.Tao(id, vaiTro, khoaId, TimeSpan.FromHours(8)),
                nguoiDungId = id,
                taiKhoan = DbHelper.S(r["TaiKhoan"]),
                hoTen = DbHelper.S(r["HoTen"]),
                vaiTro,
                khoaId,
                batBuocDoiMatKhau = batBuocDoi
            });
        }

        /// <summary>Người đang đăng nhập tự đổi mật khẩu (cùng quy tắc với trang Account/ThongTin của web).</summary>
        [HttpPost, Route("doimatkhau"), ApiAuthorize]
        public IHttpActionResult DoiMatKhau(DoiMatKhauRequest req)
        {
            if (req == null) return Loi(HttpStatusCode.BadRequest, "Thiếu dữ liệu.");
            var loi = MatKhauHelper.DoiMatKhau(NguoiDung.NguoiDungId, req.MatKhauHienTai, req.MatKhauMoi);
            if (loi != null) return Loi(HttpStatusCode.BadRequest, loi);
            return Ok(new { ok = true });
        }

        [HttpGet, Route("me"), ApiAuthorize]
        public IHttpActionResult Me()
        {
            var n = NguoiDung;
            return Ok(new { nguoiDungId = n.NguoiDungId, taiKhoan = n.TaiKhoan, hoTen = n.HoTen, vaiTro = n.VaiTro, khoaId = n.KhoaId });
        }
    }
}
