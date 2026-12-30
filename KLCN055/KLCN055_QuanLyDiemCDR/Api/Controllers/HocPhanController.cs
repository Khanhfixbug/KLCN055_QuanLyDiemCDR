using System.Data.SqlClient;
using System.Web.Http;
using KLCN055_QuanLyDiemCDR.Api.Repositories;
using KLCN055_QuanLyDiemCDR.Api.Security;
using KLCN055_QuanLyDiemCDR.Data;
using Newtonsoft.Json.Linq;

namespace KLCN055_QuanLyDiemCDR.Api.Controllers
{
    /// <summary>Học phần theo CTĐT (frmHocPhanTheoCTDT) và các chức năng học phần của WinForms. Ghi: TBM, BCNKhoa, Admin (thủ tục kiểm tra quyền theo @NguoiDungId lấy từ token).</summary>
    [RoutePrefix("api/hocphan")]
    public class HocPhanController : ApiBaseController
    {
        private const string Doc = "Admin,BCNKhoa,TBM";

        [PhamVi(Loai = "ctdtma", Tham = "maCTDT")]
        [HttpGet, Route("theoctdt"), ApiAuthorize(Roles = Doc)]
        public IHttpActionResult TheoCtdt(string maCTDT)
        {
            return Ok(DbHelper.Proc("sp_HocPhan_TheoCTDT", new SqlParameter("@MaCTDT", maCTDT)));
        }

        [PhamVi(Loai = "ctdtma", Tham = "maCTDT")]
        [HttpGet, Route("matran-theoctdt"), ApiAuthorize(Roles = Doc)]
        public IHttpActionResult MaTranTheoCtdt(string maCTDT)
        {
            return Ok(DbHelper.Proc("sp_MaTranPLO_TheoCTDT", new SqlParameter("@MaCTDT", maCTDT)));
        }

        [PhamVi(Loai = "hocphanma", Tham = "ma")]
        [HttpGet, Route("id"), ApiAuthorize(Roles = Doc)]
        public IHttpActionResult Id(string ma, string maCTDT = null)
        {
            // mã học phần chỉ duy nhất trong một CTĐT: có maCTDT thì lấy đúng CTĐT
            return Ok(DbHelper.Sql("SELECT hp.HocPhanId FROM HocPhan hp JOIN ChuongTrinhDaoTao c ON c.CTDTId = hp.CTDTId " +
                "WHERE hp.MaHocPhan=@m AND (@c IS NULL OR c.MaCTDT=@c)", new SqlParameter("@m", ma), new SqlParameter("@c", DbHelper.O(maCTDT))));
        }

        [PhamVi(Loai = "hocphanma", Tham = "ma")]
        [HttpGet, Route("matran-text"), ApiAuthorize(Roles = Doc)]
        public IHttpActionResult MaTranText(string ma, string maCTDT = null)
        {
            return Ok(DbHelper.Sql(
                "SELECT p.MaPLO + ':' + m.KyHieu AS T FROM MaTran_HocPhan_PLO m " +
                "JOIN PLO p ON p.PLOId = m.PLOId JOIN HocPhan hp ON hp.HocPhanId = m.HocPhanId " +
                "WHERE hp.HocPhanId = dbo.ufn_TimHocPhanId(@m, @c)", new SqlParameter("@m", ma), new SqlParameter("@c", DbHelper.O(maCTDT))));
        }

        [HttpPost, Route("them"), ApiAuthorize(Roles = Doc)]
        public IHttpActionResult Them(JObject b)
        {
            return Ok(ApiDb.Proc("sp_TBM_ThemHocPhan", b,
                ApiDb.T("MaCTDT", "ThuTu", "MaHocPhan", "MaTuQuan", "TenMonHoc", "KhoiKienThuc", "SoTinChi", "LoaiHP",
                        "LaHocPhanCotLoi", "BoMonId", "MaKhoaQuanLy", "SoTinChiLyThuyet", "SoTinChiThucHanh", "MaTranPLO"),
                new SqlParameter("@NguoiDungId", NguoiDung.NguoiDungId)));
        }

        /// <summary>Nhập danh sách học phần từ file mẫu Excel (base64) giống chức năng nhập Excel trên web.</summary>
        [HttpPost, Route("nhap-excel"), ApiAuthorize(Roles = Doc)]
        public IHttpActionResult NhapExcel(JObject b)
        {
            string maCTDT = (string)b?["MaCTDT"], base64 = (string)b?["FileBase64"];
            if (string.IsNullOrWhiteSpace(maCTDT) || string.IsNullOrWhiteSpace(base64))
                return Loi(System.Net.HttpStatusCode.BadRequest, "Thiếu CTĐT hoặc file Excel.");
            byte[] noiDung;
            try { noiDung = System.Convert.FromBase64String(base64); }
            catch (System.FormatException) { return Loi(System.Net.HttpStatusCode.BadRequest, "File Excel không hợp lệ."); }
            try
            {
                // Dùng lại đúng ExcelImportService của web (đọc sheet MauImportHocPhan, chỉ bỏ qua môn đã có TRONG CTĐT này)
                var kq = new KLCN055_QuanLyDiemCDR.Areas.BCN.Services.ExcelImportService()
                    .ImportHocPhanTuExcel(new TepExcel(noiDung), maCTDT.Trim(), NguoiDung.NguoiDungId);
                return Ok(new { soDongFile = kq.SoDongFile, soThemMoi = kq.SoThemMoi, soDongTrung = kq.BoQua.Count,
                                tongHocPhanCTDT = kq.TongHocPhanCTDT, danhSachTrung = kq.BoQua });
            }
            catch (System.Exception ex) when (ex.GetType() == typeof(System.Exception))   // lỗi kiểm tra dữ liệu file của ExcelImportService
            {
                return Loi(System.Net.HttpStatusCode.BadRequest, ex.Message);
            }
        }

        [HttpPut, Route("sua"), ApiAuthorize(Roles = Doc)]
        public IHttpActionResult Sua(JObject b)
        {
            // TBM không sửa thẳng: gửi yêu cầu cho BCN Khoa duyệt, cùng luồng với trang web TBM/HocPhan
            if (string.Equals(NguoiDung.VaiTro, "TBM", System.StringComparison.OrdinalIgnoreCase))
                return Ok(YeCauHocPhanApi.GuiSua(NguoiDung.NguoiDungId, b, (string)b?["MoTaYeCau"]));
            return Ok(ApiDb.Proc("sp_TBM_SuaHocPhan", b,
                ApiDb.T("MaHocPhan", "TenMonHoc", "MaTuQuan", "KhoiKienThuc", "SoTinChi", "LoaiHP", "LaHocPhanCotLoi",
                        "BoMonId", "SoTinChiLyThuyet", "SoTinChiThucHanh", "MaCTDT"),
                new SqlParameter("@NguoiDungId", NguoiDung.NguoiDungId)));
        }

        [HttpPut, Route("matran"), ApiAuthorize(Roles = "Admin,BCNKhoa")]   // TBM chỉ xem ma trận, sửa phải qua BCN Khoa
        public IHttpActionResult CapNhatMaTran(JObject b)
        {
            return Ok(ApiDb.Proc("sp_TBM_CapNhatMaTranPLO", b, ApiDb.T("MaHocPhan", "MaTranPLO", "MaCTDT"),
                new SqlParameter("@NguoiDungId", NguoiDung.NguoiDungId)));
        }

        [HttpDelete, Route("xoa/{ma}"), ApiAuthorize(Roles = Doc)]
        public IHttpActionResult Xoa(string ma, string maCTDT = null)
        {
            return Ok(DbHelper.Proc("sp_TBM_XoaHocPhan", new SqlParameter("@NguoiDungId", NguoiDung.NguoiDungId), new SqlParameter("@MaHocPhan", ma),
                new SqlParameter("@MaCTDT", DbHelper.O(maCTDT))));
        }

        /// <summary>Bọc mảng byte thành HttpPostedFileBase để gọi ExcelImportService của web (nhận file upload).</summary>
        private class TepExcel : System.Web.HttpPostedFileBase
        {
            private readonly System.IO.MemoryStream _ms;
            public TepExcel(byte[] b) { _ms = new System.IO.MemoryStream(b); }
            public override int ContentLength { get { return (int)_ms.Length; } }
            public override string FileName { get { return "import.xlsx"; } }
            public override System.IO.Stream InputStream { get { return _ms; } }
        }
    }
}
