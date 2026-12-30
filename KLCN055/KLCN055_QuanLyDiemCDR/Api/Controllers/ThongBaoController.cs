using System.Web.Http;
using KLCN055_QuanLyDiemCDR.Api.Repositories;
using KLCN055_QuanLyDiemCDR.Api.Security;

namespace KLCN055_QuanLyDiemCDR.Api.Controllers
{
    /// <summary>Thông báo của chính người gọi: mã người dùng lấy từ token, không nhận từ client.</summary>
    [RoutePrefix("api/thongbao"), ApiAuthorize]
    public class ThongBaoController : ApiBaseController
    {
        [HttpGet, Route("")]
        public IHttpActionResult CuaToi(bool chiChuaDoc = true)
        {
            return Ok(DanhMucApiRepository.ThongBaoCuaNguoiDung(NguoiDung.NguoiDungId, chiChuaDoc));
        }

        [HttpPost, Route("{id:int}/dadoc")]
        public IHttpActionResult DaDoc(int id)
        {
            DanhMucApiRepository.DanhDauDaDoc(id, NguoiDung.NguoiDungId);
            return Ok(new { ok = true });
        }
    }
}
