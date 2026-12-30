using System.Data.SqlClient;
using System.Web.Http;
using KLCN055_QuanLyDiemCDR.Api.Repositories;
using KLCN055_QuanLyDiemCDR.Api.Security;
using Newtonsoft.Json.Linq;

namespace KLCN055_QuanLyDiemCDR.Api.Controllers
{
    // Sinh tu KiemTraApi/gen_api.py: cau SQL/thu tuc chep nguyen tu form WinForms; client chi gui gia tri tham so.
    [RoutePrefix("api/duyetdiem")]
    public class DuyetDiemController : ApiBaseController
    {
        [PhamVi(Loai = "lop", Cot = "LopHocPhanId")]
        [HttpGet, Route("combo-lop"), ApiAuthorize(Roles = "Admin,BCNKhoa,TBM")]
        public IHttpActionResult GetComboLop()
        {
            var b = Query();
            // Kèm tên môn để form hiển thị "Mã lớp - Tên môn"
            return Ok(ApiDb.Bang(@"SELECT l.LopHocPhanId, l.MaLopHP, hp.TenMonHoc
                FROM LopHocPhan l JOIN HocPhan hp ON hp.HocPhanId = l.HocPhanId
                ORDER BY l.MaLopHP", b, ApiDb.T()));
        }

        [PhamVi(Loai = "lop", Tham = "l")]
        [HttpGet, Route("trangthai"), ApiAuthorize(Roles = "Admin,BCNKhoa,TBM")]
        public IHttpActionResult GetTrangthai()
        {
            var b = Query();
            var t = ApiDb.Bang("SELECT TrangThaiDuyetDiem FROM LopHocPhan WHERE LopHocPhanId=@l", b, ApiDb.T("l"));
            return Ok(new { value = t.Rows.Count > 0 && t.Rows[0][0] != System.DBNull.Value ? t.Rows[0][0] : null });
        }

        [PhamVi(Loai = "lop", Tham = "l")]
        [HttpGet, Route("lichsu"), ApiAuthorize(Roles = "Admin,BCNKhoa,TBM")]
        public IHttpActionResult GetLichsu()
        {
            var b = Query();
            return Ok(ApiDb.Bang(@"SELECT l.Buoc, l.HanhDong, l.GhiChu, l.NgayThucHien, nd.HoTen
                FROM LichSuDuyetDiem l JOIN NguoiDung nd ON nd.NguoiDungId=l.NguoiDungId WHERE l.LopHocPhanId=@l ORDER BY l.NgayThucHien DESC", b, ApiDb.T("l")));
        }

        [HttpPost, Route("tuchoi"), ApiAuthorize(Roles = "Admin,BCNKhoa,TBM")]
        public IHttpActionResult PostTuchoi(JObject body)
        {
            var b = body;
            return Ok(ApiDb.Proc("sp_TuChoiDuyetDiem", b, ApiDb.T("LopHocPhanId", "LyDo"), new SqlParameter("@NguoiDungId", NguoiDung.NguoiDungId)));
        }

        /// <summary>Ba bước duyệt điểm của frmQuiDinhDiem: chot (GV chốt gửi duyệt), ky (TBM ký duyệt), congbo (BCN công bố). Thủ tục tự kiểm tra vai trò theo @NguoiDungId lấy từ token.</summary>
        [HttpPost, Route("{buoc}"), ApiAuthorize(Roles = "Admin,BCNKhoa,TBM")]
        public IHttpActionResult Buoc(string buoc, JObject body)
        {
            string sp = buoc == "chot" ? "sp_GV_ChotDiemGuiDuyet"
                      : buoc == "ky" ? "sp_TBM_KyDuyetDiem"
                      : buoc == "congbo" ? "sp_BCN_CongBoDiem" : null;
            if (sp == null) return Loi(System.Net.HttpStatusCode.NotFound, "Không có bước duyệt này.");
            ApiDb.Proc(sp, body, ApiDb.T("LopHocPhanId"), new SqlParameter("@NguoiDungId", NguoiDung.NguoiDungId));
            return Ok(new { ok = true });
        }
    }
}
