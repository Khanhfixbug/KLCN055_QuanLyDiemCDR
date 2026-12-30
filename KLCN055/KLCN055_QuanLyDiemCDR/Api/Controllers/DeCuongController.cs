using System.Data.SqlClient;
using System.Web.Http;
using KLCN055_QuanLyDiemCDR.Api.Repositories;
using KLCN055_QuanLyDiemCDR.Api.Security;
using Newtonsoft.Json.Linq;

namespace KLCN055_QuanLyDiemCDR.Api.Controllers
{
    // Sinh tu KiemTraApi/gen_api.py: cau SQL/thu tuc chep nguyen tu form WinForms; client chi gui gia tri tham so.
    [RoutePrefix("api/decuong")]
    public class DeCuongController : ApiBaseController
    {
        [HttpGet, Route("combo-bomon"), ApiAuthorize(Roles = "Admin,BCNKhoa,TBM")]
        public IHttpActionResult GetComboBomon()
        {
            var b = Query();
            return Ok(ApiDb.Bang(@"
                    SELECT BoMonId, TenHienThi FROM (
                        SELECT 0 AS BoMonId, N'-- Tất cả bộ môn --' AS TenHienThi, 0 AS ThuTuSort
                        UNION ALL
                        SELECT bm.BoMonId, bm.TenBoMon, 1 AS ThuTuSort
                        FROM BoMon bm
                        WHERE (@IsAdmin = 1 OR bm.KhoaId = @UserKhoaId)
                    ) AS TmpTable
                    ORDER BY ThuTuSort, TenHienThi", b, ApiDb.T(), new SqlParameter("@IsAdmin", NguoiDung.VaiTro == "Admin" ? 1 : 0), new SqlParameter("@UserKhoaId", KhoaGiaTri(b))));
        }

        [HttpGet, Route("combo-hocky"), ApiAuthorize(Roles = "Admin,BCNKhoa,TBM")]
        public IHttpActionResult GetComboHocky()
        {
            var b = Query();
            return Ok(ApiDb.Bang("SELECT 0 AS HocKyId, N'-- Không chọn --' AS Ten " +
                "UNION ALL " +
                "SELECT HocKyId, N'Học kỳ ' + CAST(HocKy AS NVARCHAR(5)) + N' - ' + NamHoc AS Ten " +
                "FROM DanhMucHocKy ORDER BY Ten", b, ApiDb.T()));
        }

        [HttpGet, Route("danhsach"), ApiAuthorize(Roles = "Admin,BCNKhoa,TBM")]
        public IHttpActionResult GetDanhsach()
        {
            var b = Query();
            return Ok(ApiDb.Proc("sp_TBM_DanhSachDeCuongDuyet", b, ApiDb.T("TrangThai", "BoMonId"), new SqlParameter("@NguoiDungId", NguoiDung.NguoiDungId)));
        }

        [PhamVi(Loai = "dc", Tham = "dc")]
        [HttpGet, Route("chitiet"), ApiAuthorize(Roles = "Admin,BCNKhoa,TBM")]
        public IHttpActionResult GetChitiet()
        {
            var b = Query();
            return Ok(ApiDb.Bang(@"
                SELECT hp.HocPhanId, hp.MaHocPhan, hp.TenMonHoc, dc.TrangThai, dc.LanPheDuyet,
                       ISNULL(dc.TenTiengAnh, N'') AS TenTiengAnh, ISNULL(dc.MoTaHocPhan, N'') AS MoTaHocPhan,
                       ISNULL(nd.HoTen, N'') AS TenNguoiLap, ISNULL(dc.GhiChuTuChoi, N'') AS GhiChuTuChoi
                FROM DeCuongHocPhan dc JOIN HocPhan hp ON hp.HocPhanId = dc.HocPhanId
                LEFT JOIN NguoiDung nd ON nd.NguoiDungId = dc.NguoiLapId
                WHERE dc.DeCuongId = @dc", b, ApiDb.T("dc")));
        }

        [PhamVi(Loai = "dc", Tham = "dc")]
        [HttpGet, Route("tuchoi-gannhat"), ApiAuthorize(Roles = "Admin,BCNKhoa,TBM")]
        public IHttpActionResult GetTuchoiGannhat()
        {
            var b = Query();
            return Ok(ApiDb.Bang(@"
                SELECT TOP 1 ls.GhiChu, ls.NgayThucHien, nd.HoTen AS NguoiTuChoi
                FROM LichSuDuyetDeCuong ls JOIN NguoiDung nd ON nd.NguoiDungId = ls.NguoiDungId
                WHERE ls.DeCuongId = @dc AND (ls.HanhDong = N'TuChoi' OR ls.HanhDong = N'BCNTuChoi')
                ORDER BY ls.LichSuId DESC", b, ApiDb.T("dc")));
        }

        [PhamVi(Loai = "hocphan", Tham = "hp")]
        [HttpGet, Route("clo"), ApiAuthorize(Roles = "Admin,BCNKhoa,TBM")]
        public IHttpActionResult GetClo()
        {
            var b = Query();
            return Ok(ApiDb.Bang(@"
                SELECT c.MaCLO, ISNULL(c.MoTa, N'') AS MoTa, c.MucNangLuc, c.NguongDatPhanTram,
                       ISNULL(STRING_AGG(pl.MaPLO, ',') WITHIN GROUP (ORDER BY pl.MaPLO), '') AS AnhXaPLO
                FROM CLO c LEFT JOIN CLO_PLO cp ON cp.CLOId = c.CLOId LEFT JOIN PLO pl ON pl.PLOId = cp.PLOId
                WHERE c.HocPhanId = @hp GROUP BY c.CLOId, c.MaCLO, c.MoTa, c.MucNangLuc, c.NguongDatPhanTram
                ORDER BY c.MaCLO", b, ApiDb.T("hp")));
        }

        [PhamVi(Loai = "dc", Tham = "dc")]
        [HttpGet, Route("muctieu"), ApiAuthorize(Roles = "Admin,BCNKhoa,TBM")]
        public IHttpActionResult GetMuctieu()
        {
            var b = Query();
            return Ok(ApiDb.Bang("SELECT MaMucTieu, MoTa, PLOLienQuan, MucNangLuc FROM DeCuong_MucTieu WHERE DeCuongId=@dc ORDER BY MaMucTieu", b, ApiDb.T("dc")));
        }

        [PhamVi(Loai = "dc", Tham = "dc")]
        [HttpGet, Route("chuong"), ApiAuthorize(Roles = "Admin,BCNKhoa,TBM")]
        public IHttpActionResult GetChuong()
        {
            var b = Query();
            return Ok(ApiDb.Bang("SELECT ThuTu, TenChuong, SoTietLyThuyet, SoTietTH, SoGioTuHoc, CLODapUng FROM DeCuong_Chuong WHERE DeCuongId=@dc ORDER BY ThuTu", b, ApiDb.T("dc")));
        }

        [PhamVi(Loai = "dc", Tham = "dc")]
        [HttpGet, Route("phuongphap"), ApiAuthorize(Roles = "Admin,BCNKhoa,TBM")]
        public IHttpActionResult GetPhuongphap()
        {
            var b = Query();
            return Ok(ApiDb.Bang("SELECT TenPhuongPhap, TenCachHoc, CloKienThuc, CloKyNangCaNhan, CloNhom, CloTuChu FROM DeCuong_PhuongPhap WHERE DeCuongId=@dc", b, ApiDb.T("dc")));
        }

        [PhamVi(Loai = "dc", Tham = "dc")]
        [HttpGet, Route("tailieu"), ApiAuthorize(Roles = "Admin,BCNKhoa,TBM")]
        public IHttpActionResult GetTailieu()
        {
            var b = Query();
            return Ok(ApiDb.Bang("SELECT ThuTu, TenTaiLieu, LoaiTaiLieu FROM DeCuong_TaiLieu WHERE DeCuongId=@dc ORDER BY ThuTu", b, ApiDb.T("dc")));
        }

        [PhamVi(Loai = "dc", Tham = "dc")]
        [HttpGet, Route("lichsu"), ApiAuthorize(Roles = "Admin,BCNKhoa,TBM")]
        public IHttpActionResult GetLichsu()
        {
            var b = Query();
            return Ok(ApiDb.Bang(@"
                SELECT ls.LichSuId, ls.HanhDong, nd.HoTen AS NguoiThucHien,
                       ISNULL(ls.GhiChu, N'') AS GhiChu, ls.NgayThucHien
                FROM LichSuDuyetDeCuong ls JOIN NguoiDung nd ON nd.NguoiDungId = ls.NguoiDungId
                WHERE ls.DeCuongId = @dc ORDER BY ls.LichSuId", b, ApiDb.T("dc")));
        }

        [HttpPost, Route("tbm-duyet"), ApiAuthorize(Roles = "Admin,BCNKhoa,TBM")]
        public IHttpActionResult PostTbmDuyet(JObject body)
        {
            var b = body;
            return Ok(ApiDb.Proc("sp_TBM_DuyetDeCuong", b, ApiDb.T("DeCuongId", "GhiChu"), new SqlParameter("@NguoiDungId", NguoiDung.NguoiDungId)));
        }

        [HttpPost, Route("bcn-duyet"), ApiAuthorize(Roles = "Admin,BCNKhoa,TBM")]
        public IHttpActionResult PostBcnDuyet(JObject body)
        {
            var b = body;
            return Ok(ApiDb.Proc("sp_BCN_DuyetDeCuong", b, ApiDb.T("DeCuongId", "GhiChu"), new SqlParameter("@NguoiDungId", NguoiDung.NguoiDungId)));
        }

        [HttpPost, Route("tbm-tuchoi"), ApiAuthorize(Roles = "Admin,BCNKhoa,TBM")]
        public IHttpActionResult PostTbmTuchoi(JObject body)
        {
            var b = body;
            return Ok(ApiDb.Proc("sp_TBM_TuChoiDeCuong", b, ApiDb.T("DeCuongId", "LyDo"), new SqlParameter("@NguoiDungId", NguoiDung.NguoiDungId)));
        }

        [HttpPost, Route("bcn-tuchoi"), ApiAuthorize(Roles = "Admin,BCNKhoa,TBM")]
        public IHttpActionResult PostBcnTuchoi(JObject body)
        {
            var b = body;
            return Ok(ApiDb.Proc("sp_BCN_TuChoiDeCuong", b, ApiDb.T("DeCuongId", "LyDo"), new SqlParameter("@NguoiDungId", NguoiDung.NguoiDungId)));
        }

        [HttpPost, Route("tbm-gui-bcn"), ApiAuthorize(Roles = "Admin,BCNKhoa,TBM")]
        public IHttpActionResult PostTbmGuiBcn(JObject body)
        {
            var b = body;
            return Ok(ApiDb.Proc("sp_TBM_GuiDeCuongLenBCN", b, ApiDb.T("DeCuongId", "GhiChu"), new SqlParameter("@NguoiDungId", NguoiDung.NguoiDungId)));
        }

        [HttpPost, Route("tbm-guive-cnhp"), ApiAuthorize(Roles = "Admin,BCNKhoa,TBM")]
        public IHttpActionResult PostTbmGuiveCnhp(JObject body)
        {
            var b = body;
            return Ok(ApiDb.Proc("sp_TBM_GuiVeCNHP_KhiBCNTuChoi", b, ApiDb.T("DeCuongId", "GhiChu"), new SqlParameter("@NguoiDungId", NguoiDung.NguoiDungId)));
        }
    }
}
