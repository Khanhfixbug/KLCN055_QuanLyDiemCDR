using System.Data.SqlClient;
using System.Web.Http;
using KLCN055_QuanLyDiemCDR.Api.Repositories;
using KLCN055_QuanLyDiemCDR.Api.Security;
using Newtonsoft.Json.Linq;

namespace KLCN055_QuanLyDiemCDR.Api.Controllers
{
    // Sinh tu KiemTraApi/gen_api.py: cau SQL/thu tuc chep nguyen tu form WinForms; client chi gui gia tri tham so.
    [RoutePrefix("api/danhgia")]
    public class DanhGiaController : ApiBaseController
    {
        [PhamVi(Loai = "lop", Cot = "LopHocPhanId")]
        [HttpGet, Route("combo-lop"), ApiAuthorize(Roles = "Admin,BCNKhoa,TBM")]
        public IHttpActionResult GetComboLop()
        {
            var b = Query();
            return Ok(ApiDb.Bang("SELECT lhp.LopHocPhanId, lhp.MaLopHP + ' - ' + hp.TenMonHoc AS Ten FROM LopHocPhan lhp JOIN HocPhan hp ON hp.HocPhanId=lhp.HocPhanId", b, ApiDb.T()));
        }

        [PhamVi(Loai = "lop", Tham = "lhp")]
        [HttpGet, Route("bai-cualop"), ApiAuthorize(Roles = "Admin,BCNKhoa,TBM")]
        public IHttpActionResult GetBaiCualop()
        {
            var b = Query();
            return Ok(ApiDb.Bang("SELECT BaiKiemTraId, TenBaiKiemTra, LoaiBaiKiemTra, TiLePhanTram, ThuTu FROM BaiKiemTra WHERE LopHocPhanId=@lhp ORDER BY ThuTu", b, ApiDb.T("lhp")));
        }

        [PhamVi(Loai = "lop", Tham = "lhp")]
        [HttpGet, Route("tong-tyle"), ApiAuthorize(Roles = "Admin,BCNKhoa,TBM")]
        public IHttpActionResult GetTongTyle()
        {
            var b = Query();
            var t = ApiDb.Bang("SELECT ISNULL(SUM(TiLePhanTram),0) FROM BaiKiemTra WHERE LopHocPhanId=@lhp", b, ApiDb.T("lhp"));
            return Ok(new { value = t.Rows.Count > 0 && t.Rows[0][0] != System.DBNull.Value ? t.Rows[0][0] : null });
        }

        [HttpPost, Route("them"), ApiAuthorize(Roles = "Admin,BCNKhoa,TBM")]
        public IHttpActionResult PostThem(JObject body)
        {
            var b = body;
            if (!LopTrongPhamVi(Id(b, "lhp"))) return NgoaiPhamVi();
            ApiDb.Bang("INSERT INTO BaiKiemTra (LopHocPhanId, TenBaiKiemTra, LoaiBaiKiemTra, TiLePhanTram, ThuTu) VALUES (@lhp, @ten, @loai, @tile, 99)", b, ApiDb.T("lhp", "ten", "loai", "tile"));
            return Ok(new { ok = true });
        }

        [HttpPut, Route("sua"), ApiAuthorize(Roles = "Admin,BCNKhoa,TBM")]
        public IHttpActionResult PutSua(JObject body)
        {
            var b = body;
            if (!BaiTrongPhamVi(Id(b, "id"))) return NgoaiPhamVi();
            ApiDb.Bang("UPDATE BaiKiemTra SET TenBaiKiemTra=@ten, LoaiBaiKiemTra=@loai, TiLePhanTram=@tile WHERE BaiKiemTraId=@id", b, ApiDb.T("ten", "loai", "tile", "id"));
            return Ok(new { ok = true });
        }

        [HttpDelete, Route("xoa"), ApiAuthorize(Roles = "Admin,BCNKhoa,TBM")]
        public IHttpActionResult DeleteXoa(JObject body)
        {
            var b = body;
            if (!BaiTrongPhamVi(Id(b, "id"))) return NgoaiPhamVi();
            ApiDb.Bang("DELETE FROM BaiKiemTra WHERE BaiKiemTraId=@id", b, ApiDb.T("id"));
            return Ok(new { ok = true });
        }
    }
}
