using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Net;
using System.Web.Http;
using KLCN055_QuanLyDiemCDR.Api.Security;
using KLCN055_QuanLyDiemCDR.Data;
using KLCN055_QuanLyDiemCDR.Helpers;
using KLCN055_QuanLyDiemCDR.Repositories;

namespace KLCN055_QuanLyDiemCDR.Api.Controllers
{
    public class TaiKhoanRequest
    {
        public string TaiKhoan { get; set; }
        public string HoTen { get; set; }
        public string Email { get; set; }
        public int VaiTroId { get; set; }
        public int? KhoaId { get; set; }
        public int? BoMonId { get; set; }
        public string MatKhau { get; set; }
    }

    public class KhoaTaiKhoanRequest { public bool Khoa { get; set; } }

    public class MatKhauRequest { public string MatKhauMoi { get; set; } }

    /// <summary>Quản lý tài khoản cho WinForms, chỉ Admin. Gọi đúng các sp_Admin_* mà trang web Admin/TaiKhoan đang dùng
    /// và băm mật khẩu bằng MatKhauHelper (SHA256) để web và desktop dùng chung một mật khẩu.</summary>
    [RoutePrefix("api/taikhoan"), ApiAuthorize(Roles = "Admin")]
    public class TaiKhoanApiController : ApiBaseController
    {
        // Sinh viên được tạo khi import danh sách sinh viên nên không quản lý ở đây
        static readonly string[] VaiTroQuanLy = { "Admin", "BCNKhoa", "TBM", "CNHP", "GiangVien", "GiaoVu" };

        [HttpGet, Route("")]
        public IHttpActionResult DanhSach(string q = null, int? vaiTroId = null, int? trangThai = null)
        {
            var where = new List<string>();
            var ps = new List<SqlParameter>();
            if (!string.IsNullOrWhiteSpace(q))
            {
                where.Add("(nd.TaiKhoan LIKE @q OR nd.HoTen LIKE @q OR nd.Email LIKE @q)");
                ps.Add(new SqlParameter("@q", "%" + q.Trim() + "%"));
            }
            if (vaiTroId.HasValue) { where.Add("nd.VaiTroId = @vt"); ps.Add(new SqlParameter("@vt", vaiTroId.Value)); }
            if (trangThai.HasValue) { where.Add("nd.TrangThai = @tt"); ps.Add(new SqlParameter("@tt", trangThai.Value == 1)); }
            return Ok(DbHelper.Sql(@"
                SELECT nd.NguoiDungId, nd.TaiKhoan, nd.HoTen, nd.Email, nd.VaiTroId, vt.TenVaiTro,
                       nd.KhoaId, k.TenKhoa, gv.BoMonId, bm.TenBoMon, CAST(nd.TrangThai AS BIT) AS HoatDong
                FROM NguoiDung nd
                JOIN VaiTro vt ON vt.VaiTroId = nd.VaiTroId
                LEFT JOIN Khoa k ON k.KhoaId = nd.KhoaId
                LEFT JOIN GiangVien gv ON gv.NguoiDungId = nd.NguoiDungId
                LEFT JOIN BoMon bm ON bm.BoMonId = gv.BoMonId"
                + (where.Count > 0 ? " WHERE " + string.Join(" AND ", where) : "")
                + " ORDER BY nd.TaiKhoan", ps.ToArray()));
        }

        [HttpGet, Route("vaitro")]
        public IHttpActionResult VaiTro(bool chiQuanLy = true)
        {
            var dt = DbHelper.Sql("SELECT VaiTroId AS Id, TenVaiTro AS Ten FROM VaiTro ORDER BY VaiTroId");
            if (chiQuanLy)
                foreach (var r in dt.Rows.Cast<DataRow>().Where(r => !VaiTroQuanLy.Contains(DbHelper.S(r["Ten"]))).ToList())
                    dt.Rows.Remove(r);
            return Ok(dt);
        }

        [HttpGet, Route("khoa")]
        public IHttpActionResult Khoa() { return Ok(DbHelper.Sql("SELECT KhoaId AS Id, TenKhoa AS Ten FROM Khoa ORDER BY TenKhoa")); }

        [HttpGet, Route("bomon")]
        public IHttpActionResult BoMon() { return Ok(DbHelper.Sql("SELECT BoMonId AS Id, TenBoMon AS Ten, KhoaId FROM BoMon ORDER BY TenBoMon")); }

        [HttpPost, Route("")]
        public IHttpActionResult Them(TaiKhoanRequest r)
        {
            if (r == null || string.IsNullOrWhiteSpace(r.TaiKhoan) || string.IsNullOrWhiteSpace(r.HoTen))
                return Loi(HttpStatusCode.BadRequest, "Thiếu tài khoản hoặc họ tên.");
            KiemTraMatKhau(r.MatKhau);
            var dt = DbHelper.Proc("sp_Admin_ThemTaiKhoan",
                new SqlParameter("@NguoiDungIdThucHien", NguoiDung.NguoiDungId),
                new SqlParameter("@TaiKhoan", r.TaiKhoan.Trim()),
                new SqlParameter("@MatKhauHash", MatKhauHelper.Bam(r.MatKhau)),
                new SqlParameter("@HoTen", r.HoTen.Trim()),
                new SqlParameter("@Email", DbHelper.O(string.IsNullOrWhiteSpace(r.Email) ? null : r.Email.Trim())),
                new SqlParameter("@VaiTroId", r.VaiTroId),
                new SqlParameter("@KhoaId", DbHelper.O(r.KhoaId)));
            int? id = dt.Rows.Count > 0 && dt.Columns.Count > 0 ? DbHelper.I(dt.Rows[0][0]) : null;
            return Ok(new { nguoiDungId = id });
        }

        [HttpPut, Route("{id:int}")]
        public IHttpActionResult Sua(int id, TaiKhoanRequest r)
        {
            if (r == null || string.IsNullOrWhiteSpace(r.HoTen)) return Loi(HttpStatusCode.BadRequest, "Thiếu họ tên.");
            DbHelper.Proc("sp_Admin_SuaTaiKhoan",
                new SqlParameter("@NguoiDungIdThucHien", NguoiDung.NguoiDungId),
                new SqlParameter("@NguoiDungId", id),
                new SqlParameter("@HoTen", r.HoTen.Trim()),
                new SqlParameter("@Email", DbHelper.O(string.IsNullOrWhiteSpace(r.Email) ? null : r.Email.Trim())),
                new SqlParameter("@VaiTroId", r.VaiTroId),
                new SqlParameter("@KhoaId", DbHelper.O(r.KhoaId)));
            return Ok(new { ok = true });
        }

        /// <summary>Khoa = true: khóa tài khoản; false: mở khóa.</summary>
        [HttpPost, Route("{id:int}/khoa")]
        public IHttpActionResult DoiTrangThai(int id, KhoaTaiKhoanRequest r)
        {
            DbHelper.Proc("sp_Admin_KhoaMoTaiKhoan",
                new SqlParameter("@NguoiDungIdThucHien", NguoiDung.NguoiDungId),
                new SqlParameter("@NguoiDungId", id),
                new SqlParameter("@TrangThai", !(r != null && r.Khoa)));
            return Ok(new { ok = true });
        }

        [HttpPost, Route("{id:int}/matkhau")]
        public IHttpActionResult DatLaiMatKhau(int id, MatKhauRequest r)
        {
            var mk = r == null ? null : r.MatKhauMoi;
            KiemTraMatKhau(mk);
            DbHelper.Proc("sp_Admin_DatLaiMatKhau",
                new SqlParameter("@NguoiDungIdThucHien", NguoiDung.NguoiDungId),
                new SqlParameter("@NguoiDungId", id),
                new SqlParameter("@MatKhauHashMoi", MatKhauHelper.Bam(mk)));
            return Ok(new { ok = true });
        }

        /// <summary>Web không xóa tài khoản (giữ lịch sử điểm, duyệt); desktop cũng chỉ được khóa.</summary>
        [HttpDelete, Route("{id:int}")]
        public IHttpActionResult Xoa(int id)
        {
            return Loi(HttpStatusCode.BadRequest, "Hệ thống không xóa tài khoản để giữ lịch sử. Hãy khóa tài khoản thay vì xóa.");
        }

        private static void KiemTraMatKhau(string mk)
        {
            if (string.IsNullOrWhiteSpace(mk) || mk.Length < 6)
                throw new BusinessException("Mật khẩu phải có ít nhất 6 ký tự.");
        }
    }
}
