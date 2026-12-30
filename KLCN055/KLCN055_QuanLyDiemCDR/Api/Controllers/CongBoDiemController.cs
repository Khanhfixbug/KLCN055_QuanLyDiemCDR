using System.Data.SqlClient;
using System.Web.Http;
using KLCN055_QuanLyDiemCDR.Api.Repositories;
using KLCN055_QuanLyDiemCDR.Api.Security;
using Newtonsoft.Json.Linq;

namespace KLCN055_QuanLyDiemCDR.Api.Controllers
{
    // Sinh tu KiemTraApi/gen_api.py: cau SQL/thu tuc chep nguyen tu form WinForms; client chi gui gia tri tham so.
    [RoutePrefix("api/congbodiem")]
    public class CongBoDiemController : ApiBaseController
    {
        [HttpGet, Route("danhsach-cho-congbo"), ApiAuthorize(Roles = "Admin,BCNKhoa,TBM")]
        public IHttpActionResult GetDanhsachChoCongbo()
        {
            var b = Query();
            return Ok(ApiDb.Proc("sp_BCN_DanhSachLopChoCongBo", b, ApiDb.T(), new SqlParameter("@NguoiDungId", NguoiDung.NguoiDungId)));
        }

        [HttpPost, Route("congbo"), ApiAuthorize(Roles = "Admin,BCNKhoa,TBM")]
        public IHttpActionResult PostCongbo(JObject body)
        {
            var b = body;
            return Ok(ApiDb.Proc("sp_BCN_CongBoDiem", b, ApiDb.T("LopHocPhanId"), new SqlParameter("@NguoiDungId", NguoiDung.NguoiDungId)));
        }

        /// <summary>Chi tiết điểm một lớp: thủ tục trả 4 bảng [0] thông tin, [1] GPA, [2] CLO, [3] CĐR.</summary>
        [PhamVi(Loai = "lop", Tham = "lopHocPhanId")]
        [HttpGet, Route("chitiet"), ApiAuthorize(Roles = "Admin,BCNKhoa,TBM")]
        public IHttpActionResult Chitiet(int lopHocPhanId)
        {
            var ds = KLCN055_QuanLyDiemCDR.Data.DbHelper.ProcDataSet("sp_BCN_ChiTietDiemLop",
                new SqlParameter("@LopHocPhanId", lopHocPhanId), new SqlParameter("@NguoiDungId", NguoiDung.NguoiDungId));
            return Ok(System.Linq.Enumerable.ToList(System.Linq.Enumerable.Cast<System.Data.DataTable>(ds.Tables)));
        }
    }
}
