using System.Data.SqlClient;
using System.Web.Http;
using KLCN055_QuanLyDiemCDR.Api.Repositories;
using KLCN055_QuanLyDiemCDR.Api.Security;
using Newtonsoft.Json.Linq;

namespace KLCN055_QuanLyDiemCDR.Api.Controllers
{
    // Sinh tu KiemTraApi/gen_api.py: cau SQL/thu tuc chep nguyen tu form WinForms; client chi gui gia tri tham so.
    [RoutePrefix("api/hocphan")]
    public class HocPhanQuanLyController : ApiBaseController
    {
        [HttpPut, Route("phanbomon"), ApiAuthorize(Roles = "Admin,BCNKhoa")]   // như web: chỉ BCN Khoa phân bộ môn
        public IHttpActionResult PutPhanbomon(JObject body)
        {
            var b = body;
            return Ok(ApiDb.Proc("sp_TBM_SuaHocPhan", b, ApiDb.T("MaHocPhan", "TenMonHoc", "MaTuQuan", "KhoiKienThuc", "SoTinChi", "LoaiHP", "LaHocPhanCotLoi", "BoMonId", "SoTinChiLyThuyet", "SoTinChiThucHanh", "MaCTDT"), new SqlParameter("@NguoiDungId", NguoiDung.NguoiDungId)));
        }

        [HttpPost, Route("dexuat-sua"), ApiAuthorize(Roles = "Admin,BCNKhoa,TBM")]
        public IHttpActionResult PostDexuatSua(JObject body)
        {
            var b = body;
            // Đi vào YeCauPheDuyetHocPhan như web (BCN xem ở trang Yêu cầu sửa học phần), không dùng bảng DeXuat cũ
            if (b?["HocPhanId"] == null) return Loi(System.Net.HttpStatusCode.BadRequest, "Thiếu học phần.");
            return Ok(YeCauHocPhanApi.GuiMoTa(NguoiDung.NguoiDungId, (int)b["HocPhanId"], (string)b["NoiDung"]));
        }

        [HttpGet, Route("bomon-cuatoi"), ApiAuthorize(Roles = "Admin,BCNKhoa,TBM")]
        public IHttpActionResult GetBomonCuatoi()
        {
            var b = Query();
            return Ok(ApiDb.Bang("SELECT gv.BoMonId FROM GiangVien gv WHERE gv.NguoiDungId = @NguoiDungId", b, ApiDb.T(), new SqlParameter("@NguoiDungId", NguoiDung.NguoiDungId)));
        }

        [HttpGet, Route("danhsach-theobomon"), ApiAuthorize(Roles = "Admin,BCNKhoa,TBM")]
        public IHttpActionResult GetDanhsachTheobomon()
        {
            var b = Query();
            return Ok(ApiDb.Proc("sp_TBM_DanhSachHocPhan_TheoBoMon", b, ApiDb.T("MaCTDT"), new SqlParameter("@NguoiDungId", NguoiDung.NguoiDungId)));
        }

        [PhamVi(Loai = "ctdtma", Cot = "MaCTDT")]
        [HttpGet, Route("combo-ctdt"), ApiAuthorize(Roles = "Admin,BCNKhoa,TBM")]
        public IHttpActionResult GetComboCtdt()
        {
            var b = Query();
            return Ok(ApiDb.Bang("SELECT MaCTDT, MaCTDT + ' - ' + TenCTDT AS Ten FROM ChuongTrinhDaoTao ORDER BY MaCTDT", b, ApiDb.T()));
        }

        [HttpGet, Route("combo-khoa"), ApiAuthorize(Roles = "Admin,BCNKhoa,TBM")]
        public IHttpActionResult GetComboKhoa()
        {
            var b = Query();
            return Ok(ApiDb.Bang("SELECT MaKhoa, TenKhoa FROM Khoa ORDER BY TenKhoa", b, ApiDb.T()));
        }

        [HttpGet, Route("ma-khoa"), ApiAuthorize(Roles = "Admin,BCNKhoa,TBM")]
        public IHttpActionResult GetMaKhoa()
        {
            var b = Query();
            return Ok(ApiDb.Bang("SELECT MaKhoa FROM Khoa WHERE KhoaId = @k", b, ApiDb.T(), new SqlParameter("@k", KhoaGiaTri(b))));
        }

        [HttpGet, Route("combo-bomon-cuatoi"), ApiAuthorize(Roles = "Admin,BCNKhoa,TBM")]
        public IHttpActionResult GetComboBomonCuatoi()
        {
            var b = Query();
            return Ok(ApiDb.Bang(@"

                        SELECT bm.BoMonId, bm.MaBoMon + ' - ' + bm.TenBoMon AS Ten

                        FROM BoMon bm INNER JOIN GiangVien gv ON gv.BoMonId = bm.BoMonId

                        WHERE gv.NguoiDungId = @NguoiDungId ORDER BY bm.TenBoMon", b, ApiDb.T(), new SqlParameter("@NguoiDungId", NguoiDung.NguoiDungId)));
        }

        [PhamVi(Loai = "bomon", Cot = "BoMonId")]
        [HttpGet, Route("combo-bomon"), ApiAuthorize(Roles = "Admin,BCNKhoa,TBM")]
        public IHttpActionResult GetComboBomon()
        {
            var b = Query();
            return Ok(ApiDb.Bang(@"

                        SELECT 0 AS BoMonId, N'-- Chưa chọn --' AS Ten

                        UNION ALL

                        SELECT BoMonId, MaBoMon + ' - ' + TenBoMon AS Ten FROM BoMon ORDER BY Ten", b, ApiDb.T()));
        }

        [PhamVi(Loai = "bomon", Cot = "BoMonId")]
        [HttpGet, Route("bomon-theoma"), ApiAuthorize(Roles = "Admin,BCNKhoa,TBM")]
        public IHttpActionResult GetBomonTheoma()
        {
            var b = Query();
            return Ok(ApiDb.Bang("SELECT BoMonId FROM BoMon WHERE MaBoMon = @MaBoMon", b, ApiDb.T("MaBoMon")));
        }

        [PhamVi(Loai = "hocphanma", Tham = "m")]
        [HttpGet, Route("bomon-cuahocphan"), ApiAuthorize(Roles = "Admin,BCNKhoa,TBM")]
        public IHttpActionResult GetBomonCuahocphan()
        {
            var b = Query();
            return Ok(ApiDb.Bang("SELECT BoMonId FROM HocPhan WHERE HocPhanId = dbo.ufn_TimHocPhanId(@m, @maCTDT)", b, ApiDb.T("m", "maCTDT")));
        }
    }
}
