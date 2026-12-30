using System.Data.SqlClient;
using System.Web.Http;
using KLCN055_QuanLyDiemCDR.Api.Repositories;
using KLCN055_QuanLyDiemCDR.Api.Security;
using Newtonsoft.Json.Linq;

namespace KLCN055_QuanLyDiemCDR.Api.Controllers
{
    // Sinh tu KiemTraApi/gen_api.py: cau SQL/thu tuc chep nguyen tu form WinForms; client chi gui gia tri tham so.
    [RoutePrefix("api/hocphan")]
    public class HocPhanChiTietController : ApiBaseController
    {
        [PhamVi(Loai = "hocphan", Tham = "hp")]
        [HttpGet, Route("chitiet-thongtin"), ApiAuthorize(Roles = "Admin,BCNKhoa,TBM")]
        public IHttpActionResult GetChitietThongtin()
        {
            var b = Query();
            return Ok(ApiDb.Bang(@"
                    SELECT hp.MaHocPhan, hp.TenMonHoc, hp.SoTinChi,
                           ISNULL(hp.SoTinChiLyThuyet,0) AS LT, ISNULL(hp.SoTinChiThucHanh,0) AS TH,
                           ISNULL(nd.HoTen, N'— chưa có —') AS TenCNHP
                    FROM HocPhan hp
                    LEFT JOIN GiangVien gv ON gv.GiangVienId = hp.GiangVienChuNhiemId
                    LEFT JOIN NguoiDung nd ON nd.NguoiDungId = gv.NguoiDungId
                    WHERE hp.HocPhanId = @hp", b, ApiDb.T("hp")));
        }

        [PhamVi(Loai = "hocphan", Tham = "hp")]
        [HttpGet, Route("chitiet-nhom"), ApiAuthorize(Roles = "Admin,BCNKhoa,TBM")]
        public IHttpActionResult GetChitietNhom()
        {
            var b = Query();
            return Ok(ApiDb.Bang("SELECT TenNhom, TiLePhanTram, ThuTu FROM NhomDanhGia WHERE HocPhanId=@hp ORDER BY ThuTu", b, ApiDb.T("hp")));
        }

        [PhamVi(Loai = "hocphan", Tham = "hp")]
        [HttpGet, Route("chitiet-bai"), ApiAuthorize(Roles = "Admin,BCNKhoa,TBM")]
        public IHttpActionResult GetChitietBai()
        {
            var b = Query();
            return Ok(ApiDb.Bang(@"
                    SELECT b.TenBaiKiemTra, b.LoaiBaiKiemTra, b.TiLePhanTram, b.ThoiDiem, n.TenNhom
                    FROM BaiKiemTra_Mau b LEFT JOIN NhomDanhGia n ON n.NhomDanhGiaId = b.NhomDanhGiaId
                    WHERE b.HocPhanId=@hp ORDER BY b.ThuTu", b, ApiDb.T("hp")));
        }

        [PhamVi(Loai = "hocphan", Tham = "hp")]
        [HttpGet, Route("chitiet-tieuchi"), ApiAuthorize(Roles = "Admin,BCNKhoa,TBM")]
        public IHttpActionResult GetChitietTieuchi()
        {
            var b = Query();
            return Ok(ApiDb.Bang(@"
                    SELECT tc.ThuTuCot, tc.TenTieuChi, tc.DiemToiDa, ISNULL(c.MaCLO, N'—') AS MaCLO, b.TenBaiKiemTra
                    FROM TieuChiChamDiem_Mau tc
                    JOIN BaiKiemTra_Mau b ON b.BaiKiemTraMauId = tc.BaiKiemTraMauId
                    LEFT JOIN CLO c ON c.CLOId = tc.CLOId
                    WHERE b.HocPhanId=@hp ORDER BY b.ThuTu, tc.ThuTuCot", b, ApiDb.T("hp")));
        }
    }
}
