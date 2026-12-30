using System.Data.SqlClient;
using System.Web.Http;
using KLCN055_QuanLyDiemCDR.Api.Repositories;
using KLCN055_QuanLyDiemCDR.Api.Security;
using Newtonsoft.Json.Linq;

namespace KLCN055_QuanLyDiemCDR.Api.Controllers
{
    // Sinh tu KiemTraApi/gen_api.py: cau SQL/thu tuc chep nguyen tu form WinForms; client chi gui gia tri tham so.
    [RoutePrefix("api/tracuu")]
    public class TraCuuBoMonController : ApiBaseController
    {
        [HttpGet, Route("combo-khoa"), ApiAuthorize(Roles = "Admin,BCNKhoa,TBM")]
        public IHttpActionResult GetComboKhoa()
        {
            var b = Query();
            return Ok(ApiDb.Bang("SELECT KhoaId, TenKhoa FROM Khoa", b, ApiDb.T()));
        }

        [HttpGet, Route("hocphan-theokhoa"), ApiAuthorize(Roles = "Admin,BCNKhoa,TBM")]
        public IHttpActionResult GetHocphanTheokhoa()
        {
            var b = Query();
            return Ok(ApiDb.Bang(@"SELECT hp.MaHocPhan, hp.TenMonHoc, hp.SoTinChi, hp.LoaiHP, hp.LaHocPhanCotLoi, k.TenKhoa AS BoMonQuanLy, c.MaCTDT
                FROM HocPhan hp JOIN ChuongTrinhDaoTao c ON c.CTDTId=hp.CTDTId LEFT JOIN Khoa k ON k.KhoaId=hp.KhoaQuanLyMonHocId
                WHERE (@k = 0 OR hp.KhoaQuanLyMonHocId = @k) ORDER BY hp.ThuTu", b, ApiDb.T("k")));
        }
    }
}
