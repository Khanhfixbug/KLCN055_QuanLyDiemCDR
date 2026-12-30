using System.Data.SqlClient;
using System.Web.Http;
using KLCN055_QuanLyDiemCDR.Api.Repositories;
using KLCN055_QuanLyDiemCDR.Api.Security;
using Newtonsoft.Json.Linq;

namespace KLCN055_QuanLyDiemCDR.Api.Controllers
{
    // Sinh tu KiemTraApi/gen_api.py: cau SQL/thu tuc chep nguyen tu form WinForms; client chi gui gia tri tham so.
    [RoutePrefix("api/nhapdiem")]
    public class NhapDiemController : ApiBaseController
    {
        [PhamVi(Loai = "lop", Cot = "LopHocPhanId")]
        [HttpGet, Route("combo-lop"), ApiAuthorize(Roles = "Admin,BCNKhoa,TBM")]
        public IHttpActionResult GetComboLop()
        {
            var b = Query();
            return Ok(ApiDb.Bang("SELECT lhp.LopHocPhanId, lhp.MaLopHP + ' - ' + hp.TenMonHoc AS Ten FROM LopHocPhan lhp JOIN HocPhan hp ON hp.HocPhanId=lhp.HocPhanId", b, ApiDb.T()));
        }

        [PhamVi(Loai = "lop", Tham = "lhp")]
        [HttpGet, Route("bangdiem"), ApiAuthorize(Roles = "Admin,BCNKhoa,TBM")]
        public IHttpActionResult GetBangdiem()
        {
            var b = Query();
            return Ok(ApiDb.Bang(@"SELECT v.SinhVienId, v.MaSV, v.HoLot, v.Ten, v.TieuChiId, v.TenBaiKiemTra, v.ThuTuCot, v.TenTieuChi, v.DiemToiDa, v.DiemDat
                FROM vw_BangDiemNhap_LopHP v WHERE v.LopHocPhanId=@lhp
                ORDER BY v.MaSV, v.BaiKiemTraId, v.ThuTuCot", b, ApiDb.T("lhp")));
        }

        [HttpPost, Route("luu"), ApiAuthorize(Roles = "Admin,BCNKhoa,TBM")]
        public IHttpActionResult PostLuu(JObject body)
        {
            var b = body;
            if (!LopTrongPhamVi(Id(b, "LopHocPhanId"))) return NgoaiPhamVi();
            if (ApiDb.Bang("SELECT 1 FROM vw_BangDiemNhap_LopHP WHERE LopHocPhanId=@LopHocPhanId AND SinhVienId=@SinhVienId AND TieuChiId=@TieuChiId",
                    b, ApiDb.T("LopHocPhanId", "SinhVienId", "TieuChiId")).Rows.Count == 0)
                return NgoaiPhamVi();
            return Ok(ApiDb.Proc("sp_LuuDiemThanhPhan", b, ApiDb.T("SinhVienId", "LopHocPhanId", "TieuChiId", "DiemDat"), new SqlParameter("@NguoiDungId", NguoiDung.NguoiDungId)));
        }
    }
}
