using System.Net;
using System.Web.Http;
using KLCN055_QuanLyDiemCDR.Api.Repositories;
using KLCN055_QuanLyDiemCDR.Api.Security;

namespace KLCN055_QuanLyDiemCDR.Api.Controllers
{
    public class KhoaRequest
    {
        public string MaKhoa { get; set; }
        public string TenKhoa { get; set; }
        public string MoTa { get; set; }
    }

    [RoutePrefix("api/khoa")]
    public class KhoaController : ApiBaseController
    {
        /// <summary>Mọi vai trò đã đăng nhập (KhoaSelector cần danh sách khoa cho Admin chưa có khoa).</summary>
        [HttpGet, Route(""), ApiAuthorize]
        public IHttpActionResult DanhSach() { return Ok(DanhMucApiRepository.DanhSachKhoa()); }

        [HttpPost, Route(""), ApiAuthorize(Roles = "Admin")]
        public IHttpActionResult Them(KhoaRequest r)
        {
            if (r == null || string.IsNullOrWhiteSpace(r.MaKhoa) || string.IsNullOrWhiteSpace(r.TenKhoa))
                return Loi(HttpStatusCode.BadRequest, "Nhập đủ mã và tên khoa.");
            return Ok(new { khoaId = DanhMucApiRepository.ThemKhoa(r.MaKhoa.Trim(), r.TenKhoa.Trim(), r.MoTa == null ? null : r.MoTa.Trim()) });
        }

        [HttpPut, Route("{id:int}"), ApiAuthorize(Roles = "Admin")]
        public IHttpActionResult Sua(int id, KhoaRequest r)
        {
            if (r == null || string.IsNullOrWhiteSpace(r.MaKhoa) || string.IsNullOrWhiteSpace(r.TenKhoa))
                return Loi(HttpStatusCode.BadRequest, "Nhập đủ mã và tên khoa.");
            DanhMucApiRepository.SuaKhoa(id, r.MaKhoa.Trim(), r.TenKhoa.Trim(), r.MoTa == null ? null : r.MoTa.Trim());
            return Ok(new { ok = true });
        }

        [HttpDelete, Route("{id:int}"), ApiAuthorize(Roles = "Admin")]
        public IHttpActionResult Xoa(int id)
        {
            DanhMucApiRepository.XoaKhoa(id);
            return Ok(new { ok = true });
        }
    }
}
