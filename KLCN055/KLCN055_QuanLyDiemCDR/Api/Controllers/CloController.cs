using System.Data.SqlClient;
using System.Web.Http;
using KLCN055_QuanLyDiemCDR.Api.Repositories;
using KLCN055_QuanLyDiemCDR.Api.Security;
using Newtonsoft.Json.Linq;

namespace KLCN055_QuanLyDiemCDR.Api.Controllers
{
    // Sinh tu KiemTraApi/gen_api.py: cau SQL/thu tuc chep nguyen tu form WinForms; client chi gui gia tri tham so.
    [RoutePrefix("api/clo")]
    public class CloController : ApiBaseController
    {
        [PhamVi(Loai = "hocphan", Cot = "HocPhanId")]
        [HttpGet, Route("combo-hocphan"), ApiAuthorize(Roles = "Admin,BCNKhoa,TBM")]
        public IHttpActionResult GetComboHocphan()
        {
            var b = Query();
            return Ok(ApiDb.Bang("SELECT HocPhanId, MaHocPhan + ' - ' + TenMonHoc AS Ten FROM HocPhan ORDER BY MaHocPhan", b, ApiDb.T()));
        }

        [PhamVi(Loai = "hocphan", Cot = "HocPhanId")]
        [HttpGet, Route("danhsach"), ApiAuthorize(Roles = "Admin,BCNKhoa,TBM")]
        public IHttpActionResult GetDanhsach()
        {
            var b = Query();
            return Ok(ApiDb.Bang(@"
                    SELECT c.CLOId, c.HocPhanId, c.MaCLO, c.MoTa, c.MucNangLuc,
                           c.MucDoNangLuc_CuNhan, c.MucDoNangLuc_KySu, c.NguongDatPhanTram,
                           hp.MaHocPhan, hp.TenMonHoc
                    FROM CLO c JOIN HocPhan hp ON hp.HocPhanId = c.HocPhanId
                    ORDER BY hp.MaHocPhan, c.MaCLO", b, ApiDb.T()));
        }

        [HttpPost, Route("them"), ApiAuthorize(Roles = "Admin,BCNKhoa")]
        public IHttpActionResult PostThem(JObject body)
        {
            var b = body;
            if (!HocPhanTrongPhamVi(Id(b, "hp"))) return NgoaiPhamVi();
            ApiDb.Bang(@"INSERT INTO CLO
                    (HocPhanId, MaCLO, MoTa, MucNangLuc, MucDoNangLuc_CuNhan, MucDoNangLuc_KySu, NguongDatPhanTram)
                    VALUES (@hp,@ma,@mota,@muc,@cn,@ks,@nguong)", b, ApiDb.T("hp", "ma", "mota", "muc", "cn", "ks", "nguong"));
            return Ok(new { ok = true });
        }

        [HttpPut, Route("sua"), ApiAuthorize(Roles = "Admin,BCNKhoa")]
        public IHttpActionResult PutSua(JObject body)
        {
            var b = body;
            if (!(CloTrongPhamVi(Id(b, "id")) && HocPhanTrongPhamVi(Id(b, "hp")))) return NgoaiPhamVi();
            ApiDb.Bang(@"UPDATE CLO SET MaCLO=@ma, MoTa=@mota, MucNangLuc=@muc,
                        MucDoNangLuc_CuNhan=@cn, MucDoNangLuc_KySu=@ks, NguongDatPhanTram=@nguong, HocPhanId=@hp
                    WHERE CLOId=@id", b, ApiDb.T("ma", "mota", "muc", "cn", "ks", "nguong", "hp", "id"));
            return Ok(new { ok = true });
        }

        [HttpDelete, Route("xoa"), ApiAuthorize(Roles = "Admin,BCNKhoa")]
        public IHttpActionResult DeleteXoa(JObject body)
        {
            var b = body;
            if (!CloTrongPhamVi(Id(b, "id"))) return NgoaiPhamVi();
            ApiDb.Bang("DELETE FROM CLO WHERE CLOId=@id", b, ApiDb.T("id"));
            return Ok(new { ok = true });
        }
    }
}
