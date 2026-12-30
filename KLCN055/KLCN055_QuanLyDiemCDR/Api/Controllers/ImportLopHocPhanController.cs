using System.Data.SqlClient;
using System.Web.Http;
using KLCN055_QuanLyDiemCDR.Api.Repositories;
using KLCN055_QuanLyDiemCDR.Api.Security;
using Newtonsoft.Json.Linq;

namespace KLCN055_QuanLyDiemCDR.Api.Controllers
{
    // Sinh tu KiemTraApi/gen_api.py: cau SQL/thu tuc chep nguyen tu form WinForms; client chi gui gia tri tham so.
    [RoutePrefix("api/import-lophocphan")]
    public class ImportLopHocPhanController : ApiBaseController
    {
        [HttpGet, Route("combo-hocky"), ApiAuthorize(Roles = "Admin,BCNKhoa,TBM")]
        public IHttpActionResult GetComboHocky(string maCTDT = null)
        {
            // Có CTĐT: 12 học kỳ của CTĐT (Học kỳ 1..8, hè năm 1..4), tự tạo học kỳ còn thiếu
            if (!string.IsNullOrWhiteSpace(maCTDT))
            {
                var dt = KLCN055_QuanLyDiemCDR.Data.DbHelper.Proc("sp_HocKy_DanhSachTheoCTDT", new SqlParameter("@MaCTDT", maCTDT.Trim()));
                dt.Columns["TenHocKy"].ColumnName = "Ten";
                return Ok(dt);
            }
            var b = Query();
            return Ok(ApiDb.Bang("SELECT HocKyId, N'HK ' + CAST(HocKy AS NVARCHAR(5)) + N' - ' + NamHoc AS Ten " +
                "FROM DanhMucHocKy ORDER BY HocKyId DESC", b, ApiDb.T()));
        }

        [HttpGet, Route("hocphan-cuatoi"), ApiAuthorize(Roles = "Admin,BCNKhoa,TBM")]
        public IHttpActionResult GetHocphanCuatoi()
        {
            var b = Query();
            return Ok(ApiDb.Bang(@"
                    SELECT hp.MaHocPhan, hp.TenMonHoc, bm.TenBoMon
                    FROM HocPhan hp
                    JOIN GiangVien gv ON gv.BoMonId = hp.BoMonId
                    LEFT JOIN BoMon bm ON bm.BoMonId = hp.BoMonId
                    WHERE gv.NguoiDungId = @u", b, ApiDb.T(), new SqlParameter("@u", NguoiDung.NguoiDungId)));
        }

        /// <summary>Import lớp học phần: client đọc file Excel và gửi chuỗi JSON các dòng; thủ tục chạy trong một giao dịch và trả 2 bảng.
        /// body: hocKyId, json, maCTDT (tìm học phần theo CTĐT + khóa từ tên lớp), xemTruoc (true: chỉ kiểm tra, không ghi; hocKyId có thể bỏ trống).</summary>
        [HttpPost, Route("import"), ApiAuthorize(Roles = "Admin,BCNKhoa,TBM")]
        public IHttpActionResult Import(JObject body)
        {
            JToken hk = body == null ? null : body["hocKyId"], js = body == null ? null : body["json"];
            bool xemTruoc = body != null && body["xemTruoc"] != null && body["xemTruoc"].Type == JTokenType.Boolean && (bool)body["xemTruoc"];
            string maCTDT = body == null ? null : (string)body["maCTDT"];
            bool coHK = hk != null && hk.Type == JTokenType.Integer;
            if ((!coHK && !xemTruoc) || js == null || string.IsNullOrWhiteSpace((string)js))
                return Loi(System.Net.HttpStatusCode.BadRequest, "Thiếu học kỳ hoặc dữ liệu import.");
            var ds = KLCN055_QuanLyDiemCDR.Data.DbHelper.ProcDataSet("sp_TBM_ImportLopHocPhanTuExcel",
                new SqlParameter("@NguoiDungId", NguoiDung.NguoiDungId),
                new SqlParameter("@HocKyId", coHK ? (object)(int)hk : System.DBNull.Value), new SqlParameter("@Json", (string)js),
                new SqlParameter("@MaCTDT", string.IsNullOrWhiteSpace(maCTDT) ? (object)System.DBNull.Value : maCTDT.Trim()),
                new SqlParameter("@XemTruoc", xemTruoc));
            return Ok(System.Linq.Enumerable.ToList(System.Linq.Enumerable.Cast<System.Data.DataTable>(ds.Tables)));
        }
    }
}
