using System.Data.SqlClient;
using System.Web.Http;
using KLCN055_QuanLyDiemCDR.Api.Repositories;
using KLCN055_QuanLyDiemCDR.Api.Security;
using Newtonsoft.Json.Linq;

namespace KLCN055_QuanLyDiemCDR.Api.Controllers
{
    // Sinh tu KiemTraApi/gen_api.py: cau SQL/thu tuc chep nguyen tu form WinForms; client chi gui gia tri tham so.
    [RoutePrefix("api/dexuat")]
    public class DeXuatHocPhanController : ApiBaseController
    {
        [HttpGet, Route("danhsach"), ApiAuthorize(Roles = "Admin,BCNKhoa,TBM")]
        public IHttpActionResult GetDanhsach()
        {
            var b = Query();
            return Ok(ApiDb.Proc("sp_DanhSachDeXuatThayDoiHocPhan", b, ApiDb.T("TrangThai"), new SqlParameter("@NguoiDungId", NguoiDung.NguoiDungId)));
        }

        [HttpPost, Route("xuly"), ApiAuthorize(Roles = "Admin,BCNKhoa,TBM")]
        public IHttpActionResult PostXuly(JObject body)
        {
            var b = body;
            return Ok(ApiDb.Proc("sp_BCN_XuLyDeXuatThayDoi", b, ApiDb.T("DeXuatId", "Duyet", "LyDoTuChoi"), new SqlParameter("@NguoiDungId", NguoiDung.NguoiDungId)));
        }
    }
}
