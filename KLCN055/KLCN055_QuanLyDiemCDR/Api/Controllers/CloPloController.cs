using System.Data.SqlClient;
using System.Web.Http;
using KLCN055_QuanLyDiemCDR.Api.Repositories;
using KLCN055_QuanLyDiemCDR.Api.Security;
using Newtonsoft.Json.Linq;

namespace KLCN055_QuanLyDiemCDR.Api.Controllers
{
    // Sinh tu KiemTraApi/gen_api.py: cau SQL/thu tuc chep nguyen tu form WinForms; client chi gui gia tri tham so.
    [RoutePrefix("api/clo-plo")]
    public class CloPloController : ApiBaseController
    {
        [PhamVi(Loai = "clo", Cot = "CLOId")]
        [HttpGet, Route("combo-clo"), ApiAuthorize(Roles = "Admin,BCNKhoa,TBM")]
        public IHttpActionResult GetComboClo()
        {
            var b = Query();
            return Ok(ApiDb.Bang("SELECT c.CLOId, hp.MaHocPhan + ' | ' + c.MaCLO AS Ten FROM CLO c JOIN HocPhan hp ON hp.HocPhanId = c.HocPhanId ORDER BY hp.MaHocPhan, c.MaCLO", b, ApiDb.T()));
        }

        [PhamVi(Loai = "clo", Tham = "c")]
        [HttpGet, Route("plo-cuaclo"), ApiAuthorize(Roles = "Admin,BCNKhoa,TBM")]
        public IHttpActionResult GetPloCuaclo()
        {
            var b = Query();
            return Ok(ApiDb.Bang("SELECT p.PLOId, p.MaPLO FROM PLO p WHERE p.CTDTId = (SELECT CTDTId FROM CLO WHERE CLOId=@c) ORDER BY p.MaPLO", b, ApiDb.T("c")));
        }

        [PhamVi(Loai = "clo", Cot = "CLOId")]
        [HttpGet, Route("danhsach"), ApiAuthorize(Roles = "Admin,BCNKhoa,TBM")]
        public IHttpActionResult GetDanhsach()
        {
            var b = Query();
            return Ok(ApiDb.Bang(@"
                    SELECT cp.CLOId, cp.PLOId, c.MaCLO, hp.MaHocPhan, hp.TenMonHoc, p.MaPLO
                    FROM CLO_PLO cp
                    JOIN CLO c ON c.CLOId = cp.CLOId
                    JOIN HocPhan hp ON hp.HocPhanId = c.HocPhanId
                    JOIN PLO p ON p.PLOId = cp.PLOId
                    ORDER BY hp.MaHocPhan, c.MaCLO, p.MaPLO", b, ApiDb.T()));
        }

        [HttpPost, Route("them"), ApiAuthorize(Roles = "Admin,BCNKhoa")]
        public IHttpActionResult PostThem(JObject body)
        {
            var b = body;
            if (!(CloTrongPhamVi(Id(b, "c")) && CloVaPloCungCtdt(Id(b, "c"), Id(b, "p")))) return NgoaiPhamVi();
            ApiDb.Bang(@"IF NOT EXISTS (SELECT 1 FROM CLO_PLO WHERE CLOId=@c AND PLOId=@p)
                        INSERT INTO CLO_PLO (CLOId, PLOId) VALUES (@c,@p);", b, ApiDb.T("c", "p"));
            return Ok(new { ok = true });
        }

        [HttpDelete, Route("xoa"), ApiAuthorize(Roles = "Admin,BCNKhoa")]
        public IHttpActionResult DeleteXoa(JObject body)
        {
            var b = body;
            if (!CloTrongPhamVi(Id(b, "c"))) return NgoaiPhamVi();
            ApiDb.Bang("DELETE FROM CLO_PLO WHERE CLOId=@c AND PLOId=@p", b, ApiDb.T("c", "p"));
            return Ok(new { ok = true });
        }
    }
}
