using System.Web.Http;
using KLCN055_QuanLyDiemCDR.Api.Security;

namespace KLCN055_QuanLyDiemCDR.Api.Controllers
{
    /// <summary>Kiểm tra API còn sống (ping) và token còn hiệu lực (ping/xacthuc).</summary>
    [RoutePrefix("api/ping")]
    public class PingController : ApiBaseController
    {
        [HttpGet, Route("")]
        public IHttpActionResult Ping() { return Ok(new { ok = true }); }

        [HttpGet, Route("xacthuc"), ApiAuthorize]
        public IHttpActionResult XacThuc() { return Ok(new { nguoiDungId = NguoiDung.NguoiDungId, vaiTro = NguoiDung.VaiTro }); }
    }
}
