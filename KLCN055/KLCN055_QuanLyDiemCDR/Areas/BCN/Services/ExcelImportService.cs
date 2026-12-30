using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Web;
using KLCN055_QuanLyDiemCDR.Data;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using OfficeOpenXml;

namespace KLCN055_QuanLyDiemCDR.Areas.BCN.Services
{
    /// <summary>Kết quả import học phần của một CTĐT từ file mẫu Excel.</summary>
    public class KetQuaImportHocPhan
    {
        public int SoDongFile { get; set; }
        public int SoThemMoi { get; set; }
        public int TongHocPhanCTDT { get; set; }
        /// <summary>Dòng bị bỏ qua: "Mã HP – Tên môn: lý do" (đã có trong CTĐT, hoặc lặp mã trong file).</summary>
        public List<string> BoQua { get; set; } = new List<string>();
    }

    public class ExcelImportService
    {
        /// <summary>Sheet và 12 cột của file mẫu (Mau_Import_HocPhan.xlsx / Import_HocPhan_K14_2.xlsx).</summary>
        public const string TenSheetMau = "MauImportHocPhan";
        private static readonly string[] CotMau = { "STT", "Mã HP", "Mã tự quản", "Tên môn học", "Khối kiến thức", "Số TC",
            "Loại HP", "Cốt lõi (1/0)", "Mã Bộ môn", "TC Lý thuyết", "TC Thực hành", "PLOs (JSON)" };

        public KetQuaImportHocPhan ImportHocPhanTuExcel(HttpPostedFileBase file, string maCTDT, int nguoiDungId)
        {
            if (file == null || file.ContentLength == 0)
                throw new Exception("Vui lòng chọn file Excel để import.");
            string ext = Path.GetExtension(file.FileName).ToLower();
            if (ext != ".xlsx")
                throw new Exception("Chỉ hỗ trợ định dạng .xlsx (Excel 2007 trở lên).");

            using (var package = new ExcelPackage(file.InputStream))
            {
                // EPPlus 5+ đánh số sheet từ 0; file mẫu có thêm sheet ThongTinThem, HuongDan nên lấy theo tên
                var ws = package.Workbook.Worksheets[TenSheetMau]
                         ?? (package.Workbook.Worksheets.Count > 0 ? package.Workbook.Worksheets[0] : null);
                if (ws == null || ws.Dimension == null) throw new Exception("File Excel rỗng.");
                KiemTraTieuDe(ws);
                int endRow = ws.Dimension.End.Row;
                if (endRow < 2) throw new Exception("File không có dòng dữ liệu (chỉ có tiêu đề).");

                var ds = new JArray();
                var loi = new List<string>();
                for (int row = 2; row <= endRow; row++)
                {
                    string maHP = MaHocPhan(ws.Cells[row, 2].Value);
                    if (string.IsNullOrEmpty(maHP)) continue;
                    string viTri = "Dòng " + row + " (" + maHP + ")";
                    if (maHP.Length > 20) { loi.Add(viTri + ": mã học phần dài quá 20 ký tự."); continue; }

                    int? thuTu = So(ws.Cells[row, 1].Value, viTri, "STT", loi);
                    int? soTC = So(ws.Cells[row, 6].Value, viTri, "Số TC", loi);
                    int? cotLoi = So(ws.Cells[row, 8].Value, viTri, "Cốt lõi (1/0)", loi);
                    int? tcLT = So(ws.Cells[row, 10].Value, viTri, "TC Lý thuyết", loi);
                    int? tcTH = So(ws.Cells[row, 11].Value, viTri, "TC Thực hành", loi);
                    string ten = Chu(ws.Cells[row, 4].Value);
                    if (ten == "") loi.Add(viTri + ": thiếu tên môn học.");
                    if (soTC == null || soTC <= 0) loi.Add(viTri + ": thiếu Số TC.");

                    JToken plos = new JArray();
                    string ploText = Chu(ws.Cells[row, 12].Value);
                    if (ploText != "")
                    {
                        try { plos = JToken.Parse(ploText); if (plos.Type != JTokenType.Array) throw new JsonException(); }
                        catch (JsonException) { loi.Add(viTri + ": cột PLOs (JSON) không đúng dạng [{\"MaPLO\":\"PLO1\",\"KyHieu\":\"C3\"}]."); }
                    }

                    ds.Add(new JObject
                    {
                        ["ThuTu"] = thuTu ?? (row - 1),
                        ["MaHocPhan"] = maHP,
                        ["MaTuQuan"] = Chu(ws.Cells[row, 3].Value),
                        ["TenMonHoc"] = ten,
                        ["KhoiKienThuc"] = Chu(ws.Cells[row, 5].Value),
                        ["SoTinChi"] = soTC,
                        ["LoaiHP"] = Chu(ws.Cells[row, 7].Value) == "" ? "Bắt buộc" : Chu(ws.Cells[row, 7].Value),
                        ["CotLoi"] = (cotLoi ?? 0) != 0,
                        ["MaBoMon"] = Chu(ws.Cells[row, 9].Value) == "" ? null : Chu(ws.Cells[row, 9].Value),
                        ["TinChiLT"] = tcLT,
                        ["TinChiTH"] = tcTH,
                        ["PLOs"] = plos
                    });
                }
                if (loi.Count > 0)
                    throw new Exception("File có " + loi.Count + " lỗi, chưa import dòng nào: " + string.Join(" | ", loi.Take(10))
                                        + (loi.Count > 10 ? " | ..." : ""));
                if (ds.Count == 0) throw new Exception("Không có dòng học phần hợp lệ trong file.");

                var kqDb = DbHelper.ProcDataSet("sp_TBM_NhapHocPhanHangLoat",
                    new SqlParameter("@NguoiDungId", nguoiDungId),
                    new SqlParameter("@MaCTDT", maCTDT),
                    new SqlParameter("@Json", ds.ToString(Formatting.None)));
                var tong = kqDb.Tables[0].Rows[0];
                var kq = new KetQuaImportHocPhan
                {
                    SoDongFile = Convert.ToInt32(tong["SoDongJson"]),
                    TongHocPhanCTDT = Convert.ToInt32(tong["TongHocPhanCTDT"]),
                    SoThemMoi = tong.Table.Columns.Contains("SoThemMoi") ? Convert.ToInt32(tong["SoThemMoi"]) : 0
                };
                if (kqDb.Tables.Count > 1)
                    foreach (DataRow r in kqDb.Tables[1].Rows)
                        kq.BoQua.Add(r["MaHocPhan"] + " – " + r["TenMonHoc"] + ": " + r["LyDo"]);
                return kq;
            }
        }

        private static void KiemTraTieuDe(ExcelWorksheet ws)
        {
            for (int c = 0; c < CotMau.Length; c++)
            {
                string coTrongFile = Chu(ws.Cells[1, c + 1].Value);
                if (!string.Equals(Gon(coTrongFile), Gon(CotMau[c]), StringComparison.OrdinalIgnoreCase))
                    throw new Exception("File không đúng mẫu import học phần: cột " + (c + 1) + " phải là \"" + CotMau[c]
                        + "\" nhưng đang là \"" + coTrongFile + "\". Hãy dùng sheet \"" + TenSheetMau + "\" của file mẫu.");
            }
        }

        private static string Gon(string s) { return (s ?? "").Replace(" ", "").Trim(); }

        private static string Chu(object v) { return Convert.ToString(v, CultureInfo.InvariantCulture)?.Trim() ?? ""; }

        /// <summary>Mã HP gõ dạng số trong Excel bị mất số 0 đầu (0101109123 -> 101109123): bù lại cho đủ 10 chữ số.</summary>
        private static string MaHocPhan(object v)
        {
            if (v is double d && d == Math.Floor(d) && d > 0)
            {
                string so = d.ToString("0", CultureInfo.InvariantCulture);
                return so.Length < 10 ? so.PadLeft(10, '0') : so;
            }
            return Chu(v);
        }

        private static int? So(object v, string viTri, string tenCot, List<string> loi)
        {
            string s = Chu(v);
            if (s == "") return null;
            double d;
            if (double.TryParse(s, NumberStyles.Float, CultureInfo.InvariantCulture, out d) && d == Math.Floor(d)) return (int)d;
            loi.Add(viTri + ": cột \"" + tenCot + "\" phải là số nguyên (đang là \"" + s + "\").");
            return null;
        }
    }
}
