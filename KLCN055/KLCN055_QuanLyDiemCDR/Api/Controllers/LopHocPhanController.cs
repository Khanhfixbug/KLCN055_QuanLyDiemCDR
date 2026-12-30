using System.Net;
using System.Web.Http;
using KLCN055_QuanLyDiemCDR.Api.Repositories;
using KLCN055_QuanLyDiemCDR.Api.Security;

namespace KLCN055_QuanLyDiemCDR.Api.Controllers
{
    public class LopHocPhanRequest
    {
        public int HocPhanId { get; set; }
        public string MaLopHP { get; set; }
        public string Phong { get; set; }
    }

    /// <summary>Quản lý lớp học phần (frmLop: chỉ Admin dùng được trên desktop).</summary>
    [RoutePrefix("api/lophocphan"), ApiAuthorize(Roles = "Admin")]
    public class LopHocPhanController : ApiBaseController
    {
        [HttpGet, Route("")]
        public IHttpActionResult DanhSach() { return Ok(DanhMucApiRepository.DanhSachLop()); }

        [HttpGet, Route("hocphan-combo")]
        public IHttpActionResult HocPhanCombo() { return Ok(DanhMucApiRepository.HocPhanChoCombo()); }

        [HttpPost, Route("")]
        public IHttpActionResult Them(LopHocPhanRequest r)
        {
            if (r == null || r.HocPhanId <= 0 || string.IsNullOrWhiteSpace(r.MaLopHP))
                return Loi(HttpStatusCode.BadRequest, "Nhập Mã lớp học phần và chọn học phần.");
            DanhMucApiRepository.ThemLop(r.HocPhanId, r.MaLopHP.Trim(), r.Phong);
            return Ok(new { ok = true });
        }

        [HttpPut, Route("{id:int}")]
        public IHttpActionResult Sua(int id, LopHocPhanRequest r)
        {
            if (r == null || r.HocPhanId <= 0 || string.IsNullOrWhiteSpace(r.MaLopHP))
                return Loi(HttpStatusCode.BadRequest, "Nhập Mã lớp học phần và chọn học phần.");
            DanhMucApiRepository.SuaLop(id, r.HocPhanId, r.MaLopHP.Trim(), r.Phong == null ? null : r.Phong.Trim());
            return Ok(new { ok = true });
        }

        [HttpDelete, Route("{id:int}")]
        public IHttpActionResult Xoa(int id)
        {
            DanhMucApiRepository.XoaLop(id);
            return Ok(new { ok = true });
        }
    }
}
