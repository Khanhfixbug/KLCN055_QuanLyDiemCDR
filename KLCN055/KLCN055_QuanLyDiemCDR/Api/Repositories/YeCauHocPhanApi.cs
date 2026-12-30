using System.Data;
using System.Data.SqlClient;
using KLCN055_QuanLyDiemCDR.Data;
using Newtonsoft.Json.Linq;

namespace KLCN055_QuanLyDiemCDR.Api.Repositories
{
    /// <summary>TBM sửa học phần trên desktop = gửi yêu cầu cho BCN Khoa duyệt, đi chung bảng YeCauPheDuyetHocPhan
    /// với trang web TBM/HocPhan (sp_TBM_GuiYeCauSuaHocPhan), để BCN thấy cả trên web lẫn desktop.</summary>
    public static class YeCauHocPhanApi
    {
        /// <summary>body: MaHocPhan + các trường sửa (TenMonHoc, MaTuQuan, KhoiKienThuc, SoTinChi, SoTinChiLyThuyet,
        /// SoTinChiThucHanh, LoaiHP, LaHocPhanCotLoi). JSON đề xuất cùng dạng web tạo. Trả KetQua = 'ChoDuyet' như desktop chờ.</summary>
        public static DataTable GuiSua(int nguoiDungId, JObject body, string moTa)
        {
            var de = new JObject();
            foreach (var k in new[] { "TenMonHoc", "MaTuQuan", "KhoiKienThuc", "SoTinChi", "SoTinChiLyThuyet", "SoTinChiThucHanh", "LoaiHP", "LaHocPhanCotLoi" })
                de[k] = body?[k] ?? JValue.CreateNull();
            return Gui(nguoiDungId, (string)body?["MaHocPhan"], de.ToString(Newtonsoft.Json.Formatting.None), moTa, (string)body?["MaCTDT"]);
        }

        /// <summary>Yêu cầu chỉ có nội dung mô tả (desktop "Gửi đề xuất"): JSON đề xuất rỗng, BCN đọc mô tả rồi duyệt/từ chối.</summary>
        public static DataTable GuiMoTa(int nguoiDungId, int hocPhanId, string noiDung)
        {
            var ma = DbHelper.Sql("SELECT hp.MaHocPhan, c.MaCTDT FROM HocPhan hp JOIN ChuongTrinhDaoTao c ON c.CTDTId = hp.CTDTId WHERE hp.HocPhanId = @id", new SqlParameter("@id", hocPhanId));
            if (ma.Rows.Count == 0) throw new KLCN055_QuanLyDiemCDR.Repositories.BusinessException("Không tìm thấy học phần.");
            noiDung = (noiDung ?? "").Trim();
            if (noiDung.Length == 0) throw new KLCN055_QuanLyDiemCDR.Repositories.BusinessException("Nhập nội dung yêu cầu.");
            return Gui(nguoiDungId, DbHelper.S(ma.Rows[0][0]), "{}", noiDung.Length > 500 ? noiDung.Substring(0, 500) : noiDung, DbHelper.S(ma.Rows[0][1]));
        }

        /// <summary>maCTDT: mã học phần chỉ duy nhất trong một CTĐT nên truyền kèm CTĐT khi biết.</summary>
        private static DataTable Gui(int nguoiDungId, string maHocPhan, string jsonDeXuat, string moTa, string maCTDT = null)
        {
            DbHelper.Proc("sp_TBM_GuiYeCauSuaHocPhan",
                new SqlParameter("@NguoiDungId", nguoiDungId),
                new SqlParameter("@MaHocPhan", (object)maHocPhan ?? System.DBNull.Value),
                new SqlParameter("@JsonDeXuat", jsonDeXuat),
                new SqlParameter("@JsonMaTranPLO", System.DBNull.Value),
                new SqlParameter("@MoTaYeCau", DbHelper.O(string.IsNullOrWhiteSpace(moTa) ? null : moTa)),
                new SqlParameter("@MaCTDT", DbHelper.O(string.IsNullOrWhiteSpace(maCTDT) ? null : maCTDT)));
            var kq = new DataTable();
            kq.Columns.Add("KetQua");
            kq.Rows.Add("ChoDuyet");
            return kq;
        }
    }
}
