using System.Data.SqlClient;
using System.Web.Http;
using KLCN055_QuanLyDiemCDR.Api.Repositories;
using KLCN055_QuanLyDiemCDR.Api.Security;
using Newtonsoft.Json.Linq;

namespace KLCN055_QuanLyDiemCDR.Api.Controllers
{
    // Sinh tu KiemTraApi/gen_api.py: cau SQL/thu tuc chep nguyen tu form WinForms; client chi gui gia tri tham so.
    [RoutePrefix("api/plo")]
    public class PloController : ApiBaseController
    {
        [PhamVi(Loai = "ctdt", Cot = "CTDTId")]
        [HttpGet, Route("combo-ctdt"), ApiAuthorize(Roles = "Admin,BCNKhoa,TBM")]
        public IHttpActionResult GetComboCtdt()
        {
            var b = Query();
            return Ok(ApiDb.Bang("SELECT CTDTId, TenCTDT FROM ChuongTrinhDaoTao ORDER BY MaCTDT", b, ApiDb.T()));
        }

        [PhamVi(Loai = "ctdt", Cot = "CTDTId")]
        [HttpGet, Route("danhsach"), ApiAuthorize(Roles = "Admin,BCNKhoa,TBM")]
        public IHttpActionResult GetDanhsach()
        {
            var b = Query();
            return Ok(ApiDb.Bang(@"
                    SELECT p.PLOId, p.CTDTId, p.MaPLO, p.NoiDungPLO,
                           p.MucDoNangLuc_CuNhan, p.MucDoNangLuc_KySu, p.ThuTu, c.TenCTDT
                    FROM PLO p JOIN ChuongTrinhDaoTao c ON c.CTDTId = p.CTDTId
                    ORDER BY c.MaCTDT, p.ThuTu, p.MaPLO", b, ApiDb.T()));
        }

        [HttpPost, Route("them"), ApiAuthorize(Roles = "Admin,BCNKhoa")]
        public IHttpActionResult PostThem(JObject body)
        {
            var b = body;
            if (!CtdtTrongPhamVi(Id(b, "ct"))) return NgoaiPhamVi();
            ApiDb.Bang(@"INSERT INTO PLO
                    (CTDTId, MaPLO, NoiDungPLO, MucDoNangLuc_CuNhan, MucDoNangLuc_KySu, ThuTu)
                    VALUES (@ct,@ma,@nd,@cn,@ks,@tt)", b, ApiDb.T("ct", "ma", "nd", "cn", "ks", "tt"));
            return Ok(new { ok = true });
        }

        [HttpPut, Route("sua"), ApiAuthorize(Roles = "Admin,BCNKhoa")]
        public IHttpActionResult PutSua(JObject body)
        {
            var b = body;
            if (!(PloTrongPhamVi(Id(b, "id")) && CtdtTrongPhamVi(Id(b, "ct")))) return NgoaiPhamVi();
            ApiDb.Bang(@"UPDATE PLO SET MaPLO=@ma, NoiDungPLO=@nd,
                        MucDoNangLuc_CuNhan=@cn, MucDoNangLuc_KySu=@ks, ThuTu=@tt, CTDTId=@ct
                    WHERE PLOId=@id", b, ApiDb.T("ma", "nd", "cn", "ks", "tt", "ct", "id"));
            return Ok(new { ok = true });
        }

        [HttpDelete, Route("xoa"), ApiAuthorize(Roles = "Admin,BCNKhoa")]
        public IHttpActionResult DeleteXoa(JObject body)
        {
            var b = body;
            if (!PloTrongPhamVi(Id(b, "id"))) return NgoaiPhamVi();
            ApiDb.Bang("DELETE FROM PLO WHERE PLOId=@id", b, ApiDb.T("id"));
            return Ok(new { ok = true });
        }
    }
}
