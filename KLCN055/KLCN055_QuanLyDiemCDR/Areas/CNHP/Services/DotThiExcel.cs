using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.IO;
using System.Linq;
using Newtonsoft.Json;
using OfficeOpenXml;
using OfficeOpenXml.Style;
using KLCN055_QuanLyDiemCDR.Repositories;

namespace KLCN055_QuanLyDiemCDR.Areas.CNHP.Services
{
    /// <summary>Kết quả đọc file bảng điểm thi tập trung.</summary>
    public class BangDiemThi
    {
        public string Json { get; set; }                          // cho sp_DotThi_NhapDiem
        public Dictionary<string, decimal> ToiDa { get; set; }   // điểm tối đa từng CLO (rỗng nếu file không có khối câu hỏi)
        public string CamThiJson { get; set; }                    // null nếu file không có cột Ghi chú
        public string MaHocPhan { get; set; }                     // ô "Mã học phần" đầu file (null nếu không có)
        public int? HocKy { get; set; }                           // ô "Học kỳ" (1, 2, 3 hoặc "HK1")
        public string NamHoc { get; set; }                        // ô "Năm học", ví dụ 2025-2026
        public Dictionary<string, string> LopTheoSV { get; set; } // MSSV -> mã lớp học phần ghi trong file
    }

    /// <summary>Đọc bảng điểm thi tập trung (thành JSON cho sp_DotThi_NhapDiem) và xuất Excel của đợt thi.</summary>
    public static class DotThiExcel
    {
        // Nhãn khối thông tin đầu file: sửa các ô này là file dùng được cho học phần / học kỳ khác
        private const string NhanMaHP = "mã học phần", NhanHocKy = "học kỳ", NhanNamHoc = "năm học";
        private static readonly string[] CotLopHP = { "lớp học phần", "mã lớp hp", "mã lớp học phần" };

        private static string Nhan(object v) => S(v).TrimEnd(':').Trim().ToLowerInvariant();

        /// <summary>Giá trị ô đầu tiên khác rỗng bên phải nhãn (tìm ở các dòng phía trên tiêu đề); null nếu không có nhãn.</summary>
        private static string GiaTriSauNhan(ExcelWorksheet ws, int dongToiDa, int cot, string nhan)
        {
            for (int r = 1; r < dongToiDa; r++)
                for (int c = 1; c < cot; c++)
                    if (Nhan(ws.Cells[r, c].Value) == nhan)
                        for (int k = c + 1; k <= cot; k++)
                        {
                            string v = S(ws.Cells[r, k].Value);
                            if (v != "") return v;
                        }
            return null;
        }
        // Cột thông tin được bỏ qua khi đọc bảng điểm; mọi cột khác là cột CLO
        private static readonly string[] CotThongTin =
        {
            "stt", "mssv", "mã sv", "masv", "mã số sinh viên", "họ lót", "họ", "tên", "họ tên", "họ và tên",
            "lớp", "lớp học phần", "mã lớp hp", "mã lớp học phần", "ghi chú", "tổng điểm", "tổng", "tổng cộng"
        };
        private static readonly string[] CotGhiChu = { "ghi chú", "tình trạng" };
        private static readonly string[] CotMaSV = { "mssv", "mã sv", "masv", "mã số sinh viên" };

        private static string S(object v) => v == null ? "" : Convert.ToString(v, CultureInfo.InvariantCulture).Trim();

        /// <summary>Dòng 1 là tiêu đề: cột MSSV và mỗi cột CLO (tên cột = mã CLO, ví dụ CLO1). Ô điểm trống = 0.</summary>
        /// <param name="camThiJson">JSON danh sách cấm thi từ cột "Ghi chú" (ghi "Cấm thi"); null nếu file không có cột Ghi chú. Dòng ghi "Vắng" hoặc "Cấm thi" không nhập điểm (0 điểm).</param>
        /// <param name="toiDa">Điểm tối đa từng CLO cộng từ dòng "Điểm tối đa" của khối câu hỏi; rỗng nếu file không có khối này.</param>
        public static BangDiemThi DocBangDiem(Stream st)
        {
            var ds = new List<object>();
            var camThi = new List<object>();
            bool cotGhiChuCoMat = false;
            var kq = new BangDiemThi { LopTheoSV = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase) };
            var toiDa = new Dictionary<string, decimal>(StringComparer.OrdinalIgnoreCase);
            kq.ToiDa = toiDa;
            ExcelPackage pkg;
            try
            {
                pkg = new ExcelPackage(st);
                var _ = pkg.Workbook.Worksheets.Count;
            }
            catch (Exception) { throw new BusinessException("Tệp không phải file Excel .xlsx hợp lệ."); }
            using (pkg)
            {
                if (pkg.Workbook.Worksheets.Count == 0) throw new BusinessException("File Excel không có sheet nào.");
                var ws = pkg.Workbook.Worksheets[0];
                int cuoi = ws.Dimension == null ? 0 : ws.Dimension.End.Row;
                int cot = ws.Dimension == null ? 0 : ws.Dimension.End.Column;

                // Dòng tiêu đề = dòng đầu tiên có ô MSSV (phía trên có thể có khối thông tin và khối "Câu / Nội dung / CLO / Điểm tối đa")
                int dongH = 0, cotSV = 0;
                for (int r = 1; r <= Math.Min(cuoi, 40) && dongH == 0; r++)
                    for (int c = 1; c <= cot; c++)
                        if (CotMaSV.Contains(S(ws.Cells[r, c].Value).ToLowerInvariant())) { dongH = r; cotSV = c; break; }
                if (dongH == 0) throw new BusinessException("Không tìm thấy cột MSSV ở tiêu đề.");

                // Khối thông tin: Mã học phần / Học kỳ / Năm học (để trống thì hệ thống dùng học phần đang chọn trên trang)
                kq.MaHocPhan = GiaTriSauNhan(ws, dongH, cot, NhanMaHP);
                kq.NamHoc = GiaTriSauNhan(ws, dongH, cot, NhanNamHoc);
                string hk = GiaTriSauNhan(ws, dongH, cot, NhanHocKy);
                if (hk != null)
                {
                    string so = new string(hk.Where(char.IsDigit).ToArray());
                    int n;
                    if (!int.TryParse(so, out n)) throw new BusinessException("Ô \"Học kỳ\" đầu file phải là số học kỳ (ví dụ 1, 2 hoặc HK1).");
                    kq.HocKy = n;
                }
                int cotLop = 0;
                for (int c = 1; c <= cot && cotLop == 0; c++)
                    if (CotLopHP.Contains(S(ws.Cells[dongH, c].Value).ToLowerInvariant())) cotLop = c;

                // Dòng "CLO" phía trên tiêu đề: nếu có thì mỗi cột câu hỏi lấy CLO ở dòng đó và điểm các câu cùng CLO được cộng lại
                int dongCLO = 0, cotNhan = 0;
                for (int r = 1; r < dongH && dongCLO == 0; r++)
                    for (int c = 1; c <= cot; c++)
                        if (S(ws.Cells[r, c].Value).ToLowerInvariant() == "clo") { dongCLO = r; cotNhan = c; break; }

                // Dòng "Điểm tối đa" cùng cột nhãn với dòng "CLO"
                int dongTD = 0;
                for (int r = 1; r < dongH && dongCLO > 0 && dongTD == 0; r++)
                    if (S(ws.Cells[r, cotNhan].Value).ToLowerInvariant().StartsWith("điểm tối đa")) dongTD = r;

                var cotCLO = new Dictionary<int, string>();
                int cotGhiChu = 0;
                for (int c = 1; c <= cot; c++)
                {
                    string h = S(ws.Cells[dongH, c].Value);
                    if (CotGhiChu.Contains(h.ToLowerInvariant())) { cotGhiChu = c; continue; }
                    if (h == "" || c == cotSV || CotThongTin.Contains(h.ToLowerInvariant())) continue;
                    string ma = dongCLO > 0 ? S(ws.Cells[dongCLO, c].Value) : h;
                    if (ma != "") cotCLO[c] = ma;
                }
                cotGhiChuCoMat = cotGhiChu > 0;
                if (cotCLO.Count == 0) throw new BusinessException("Không tìm thấy cột điểm nào (tên cột là mã CLO, hoặc có dòng CLO phía trên các cột câu hỏi).");

                if (dongTD > 0)
                    foreach (var kv in cotCLO)
                    {
                        string t = S(ws.Cells[dongTD, kv.Key].Value).Replace(',', '.');
                        decimal d;
                        if (!decimal.TryParse(t, NumberStyles.Number, CultureInfo.InvariantCulture, out d) || d < 0)
                            throw new BusinessException("Ô " + ws.Cells[dongTD, kv.Key].Address + " (điểm tối đa của câu) không phải số hợp lệ.");
                        decimal cu; toiDa.TryGetValue(kv.Value, out cu); toiDa[kv.Value] = cu + d;
                    }

                for (int r = dongH + 1; r <= cuoi; r++)
                {
                    string sv = S(ws.Cells[r, cotSV].Value);
                    if (sv == "") continue;
                    if (cotLop > 0 && S(ws.Cells[r, cotLop].Value) != "") kq.LopTheoSV[sv] = S(ws.Cells[r, cotLop].Value);

                    // Cột Ghi chú: "Cấm thi" -> vào danh sách cấm thi, "Vắng" -> không có điểm; cả hai đều 0 điểm
                    if (cotGhiChu > 0)
                    {
                        string gc = S(ws.Cells[r, cotGhiChu].Value);
                        string k = gc.ToLowerInvariant();
                        if (k.Contains("cấm thi")) { camThi.Add(new { MaSV = sv, GhiChu = gc }); continue; }
                        if (k.Contains("vắng")) continue;
                    }
                    if (dongCLO == 0)
                    {
                        foreach (var kv in cotCLO)
                            ds.Add(new { MaSV = sv, MaCLO = kv.Value, Diem = S(ws.Cells[r, kv.Key].Value) });
                        continue;
                    }
                    var tong = new Dictionary<string, decimal>();
                    foreach (var kv in cotCLO)
                    {
                        string t = S(ws.Cells[r, kv.Key].Value).Replace(',', '.');
                        decimal d = 0;
                        if (t != "" && !decimal.TryParse(t, NumberStyles.Number, CultureInfo.InvariantCulture, out d))
                            throw new BusinessException("Ô " + ws.Cells[r, kv.Key].Address + " (MSSV " + sv + ") không phải số.");
                        decimal cu; tong.TryGetValue(kv.Value, out cu); tong[kv.Value] = cu + d;
                    }
                    foreach (var kv in tong)
                        ds.Add(new { MaSV = sv, MaCLO = kv.Key, Diem = kv.Value.ToString(CultureInfo.InvariantCulture) });
                }
            }
            if (cotGhiChuCoMat) kq.CamThiJson = JsonConvert.SerializeObject(camThi);
            if (ds.Count == 0) throw new BusinessException("File không có dòng điểm nào (dữ liệu bắt đầu sau dòng tiêu đề).");
            kq.Json = JsonConvert.SerializeObject(ds);
            return kq;
        }

        /// <summary>Vừa cột theo vùng bảng (từ dòng tiêu đề đến dòng cuối), không tính dòng tiêu đề trang ở A1; cột STT hẹp, căn giữa.</summary>
        private static void VuaCot(ExcelWorksheet ws, int dongTieuDe, int dongCuoi, int soCot)
        {
            ws.Cells[dongTieuDe, 1, Math.Max(dongCuoi, dongTieuDe), soCot].AutoFitColumns(8, 40);
            ws.Column(1).Width = 6;
            ws.Cells[dongTieuDe, 1, Math.Max(dongCuoi, dongTieuDe), 1].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
            ws.View.FreezePanes(dongTieuDe + 1, 1);
        }

        private static void KieuDong(ExcelRange r)
        {
            r.Style.Font.Bold = true;
            r.Style.Fill.PatternType = ExcelFillStyle.Solid;
            r.Style.Fill.BackgroundColor.SetColor(System.Drawing.Color.LightGray);
        }

        /// <summary>Tổng hợp: sheet Tổng hợp (điểm từng CLO + tổng), Thống kê (theo CLO và theo lớp), Vắng - Cấm thi.
        /// chiTiet = sp_DotThi_ChiTiet (0 đầu, 1 thang điểm, 2 lớp, 3 thống kê CLO); ketQua = sp_DotThi_KetQuaTongHop.</summary>
        public static byte[] XuatTongHop(DataSet chiTiet, DataSet ketQua)
        {
            var dau = chiTiet.Tables[0].Rows[0];
            var lop = chiTiet.Tables[2];
            var thongKeCLO = chiTiet.Tables[3];
            var theoSV = ketQua.Tables[0];
            var diem = ketQua.Tables[1].AsEnumerable()
                .ToDictionary(r => Convert.ToInt32(r["SinhVienId"]) + "|" + S(r["MaCLO"]), r => Convert.ToDecimal(r["Diem"]));
            string tieuDe = "Điểm thi tập trung – " + S(dau["TenMonHoc"]) + " (" + S(dau["MaHocPhan"]) + ") – HK" + S(dau["HocKy"]) + " " + S(dau["NamHoc"]);

            using (var p = new ExcelPackage())
            {
                var ws = p.Workbook.Worksheets.Add("Tổng hợp");
                ws.Cells[1, 1].Value = tieuDe; ws.Cells[1, 1].Style.Font.Bold = true;
                var heads = new List<string> { "STT", "MSSV", "Họ lót", "Tên", "Lớp", "Lớp học phần" };
                var cloMa = thongKeCLO.AsEnumerable().Select(r => S(r["MaCLO"])).ToList();
                heads.AddRange(thongKeCLO.AsEnumerable().Select(r => S(r["MaCLO"]) + " (/" + Convert.ToDecimal(r["DiemToiDa"]).ToString("0.##", CultureInfo.InvariantCulture) + ")"));
                heads.Add("Tổng điểm"); heads.Add("Ghi chú");
                for (int i = 0; i < heads.Count; i++) ws.Cells[3, i + 1].Value = heads[i];
                KieuDong(ws.Cells[3, 1, 3, heads.Count]);
                int row = 4, stt = 1;
                foreach (DataRow r in theoSV.Rows)
                {
                    int c = 1;
                    ws.Cells[row, c++].Value = stt++;
                    ws.Cells[row, c++].Value = S(r["MaSV"]); ws.Cells[row, c++].Value = S(r["HoLot"]); ws.Cells[row, c++].Value = S(r["Ten"]);
                    ws.Cells[row, c++].Value = S(r["Lop"]); ws.Cells[row, c++].Value = S(r["MaLopHP"]);
                    foreach (var ma in cloMa)
                    {
                        decimal d; diem.TryGetValue(Convert.ToInt32(r["SinhVienId"]) + "|" + ma, out d);
                        ws.Cells[row, c++].Value = d;
                    }
                    ws.Cells[row, c++].Value = Convert.ToDecimal(r["TongDiem"]);
                    string tt = S(r["TrangThai"]);
                    ws.Cells[row, c].Value = tt == "V" ? "Vắng" : tt == "CT" ? "Cấm thi" : "";
                    row++;
                }
                VuaCot(ws, 3, row - 1, heads.Count);

                // Thống kê
                var tk = p.Workbook.Worksheets.Add("Thống kê");
                tk.Cells[1, 1].Value = "Thống kê theo CLO (sinh viên có điểm)"; tk.Cells[1, 1].Style.Font.Bold = true;
                string[] h1 = { "CLO", "Điểm tối đa", "Số SV", "Điểm TB", "Số SV đạt", "Tỉ lệ đạt (%)" };
                for (int i = 0; i < h1.Length; i++) tk.Cells[2, i + 1].Value = h1[i];
                KieuDong(tk.Cells[2, 1, 2, h1.Length]);
                int t = 3;
                foreach (DataRow r in thongKeCLO.Rows)
                {
                    int sv = Convert.ToInt32(r["SoSV"]), dat = Convert.ToInt32(r["SoSVDat"]);
                    tk.Cells[t, 1].Value = S(r["MaCLO"]); tk.Cells[t, 2].Value = Convert.ToDecimal(r["DiemToiDa"]);
                    tk.Cells[t, 3].Value = sv; tk.Cells[t, 4].Value = r["DiemTB"] == DBNull.Value ? 0m : Convert.ToDecimal(r["DiemTB"]);
                    tk.Cells[t, 5].Value = dat; tk.Cells[t, 6].Value = sv == 0 ? 0 : Math.Round(dat * 100.0 / sv, 1);
                    t++;
                }
                t += 2;
                tk.Cells[t, 1].Value = "Thống kê theo lớp học phần"; tk.Cells[t, 1].Style.Font.Bold = true; t++;
                string[] h2 = { "Lớp", "Sĩ số", "Có điểm", "Vắng", "Cấm thi", "Điểm TB (có điểm)" };
                for (int i = 0; i < h2.Length; i++) tk.Cells[t, i + 1].Value = h2[i];
                KieuDong(tk.Cells[t, 1, t, h2.Length]); t++;
                foreach (DataRow r in lop.Rows)
                {
                    var co = theoSV.AsEnumerable().Where(x => S(x["MaLopHP"]) == S(r["MaLopHP"]) && S(x["TrangThai"]) == "OK").ToList();
                    tk.Cells[t, 1].Value = S(r["MaLopHP"]); tk.Cells[t, 2].Value = Convert.ToInt32(r["SiSo"]);
                    tk.Cells[t, 3].Value = Convert.ToInt32(r["SoCoDiem"]); tk.Cells[t, 4].Value = Convert.ToInt32(r["SoVang"]);
                    tk.Cells[t, 5].Value = Convert.ToInt32(r["SoCamThi"]);
                    tk.Cells[t, 6].Value = co.Count == 0 ? 0m : Math.Round(co.Average(x => Convert.ToDecimal(x["TongDiem"])), 2);
                    t++;
                }
                tk.Column(1).Width = 24;
                for (int c = 2; c <= 6; c++) tk.Column(c).Width = 18;

                // Vắng - cấm thi
                var vc = p.Workbook.Worksheets.Add("Vắng - Cấm thi");
                string[] h3 = { "STT", "MSSV", "Họ lót", "Tên", "Lớp học phần", "Tình trạng" };
                for (int i = 0; i < h3.Length; i++) vc.Cells[1, i + 1].Value = h3[i];
                KieuDong(vc.Cells[1, 1, 1, h3.Length]);
                int v = 2, s2 = 1;
                foreach (DataRow r in theoSV.Rows.Cast<DataRow>().Where(r => S(r["TrangThai"]) != "OK"))
                {
                    vc.Cells[v, 1].Value = s2++; vc.Cells[v, 2].Value = S(r["MaSV"]); vc.Cells[v, 3].Value = S(r["HoLot"]); vc.Cells[v, 4].Value = S(r["Ten"]);
                    vc.Cells[v, 5].Value = S(r["MaLopHP"]); vc.Cells[v, 6].Value = S(r["TrangThai"]) == "V" ? "Vắng" : "Cấm thi";
                    v++;
                }
                vc.Cells.AutoFitColumns();

                // Mỗi lớp học phần một sheet: sinh viên của lớp đó kèm điểm từng CLO và tổng điểm
                foreach (DataRow l in lop.Rows)
                {
                    string ma = S(l["MaLopHP"]);
                    string ten = new string(ma.Where(ch => "[]:*?/\\".IndexOf(ch) < 0).ToArray());
                    if (ten.Length > 31) ten = ten.Substring(0, 31);
                    var sl = p.Workbook.Worksheets.Add(ten == "" ? "Lop" + (p.Workbook.Worksheets.Count + 1) : ten);
                    sl.Cells[1, 1].Value = "Lớp học phần " + ma; sl.Cells[1, 1].Style.Font.Bold = true;
                    var hl = new List<string> { "STT", "MSSV", "Họ lót", "Tên", "Lớp" };
                    hl.AddRange(thongKeCLO.AsEnumerable().Select(r => S(r["MaCLO"]) + " (/" + Convert.ToDecimal(r["DiemToiDa"]).ToString("0.##", CultureInfo.InvariantCulture) + ")"));
                    hl.Add("Tổng điểm"); hl.Add("Ghi chú");
                    for (int i = 0; i < hl.Count; i++) sl.Cells[3, i + 1].Value = hl[i];
                    KieuDong(sl.Cells[3, 1, 3, hl.Count]);
                    int rr = 4, st = 1;
                    foreach (DataRow r in theoSV.Rows.Cast<DataRow>().Where(x => S(x["MaLopHP"]) == ma))
                    {
                        int c = 1;
                        sl.Cells[rr, c++].Value = st++;
                        sl.Cells[rr, c++].Value = S(r["MaSV"]); sl.Cells[rr, c++].Value = S(r["HoLot"]);
                        sl.Cells[rr, c++].Value = S(r["Ten"]); sl.Cells[rr, c++].Value = S(r["Lop"]);
                        foreach (var m in cloMa)
                        {
                            decimal d; diem.TryGetValue(Convert.ToInt32(r["SinhVienId"]) + "|" + m, out d);
                            sl.Cells[rr, c++].Value = d;
                        }
                        sl.Cells[rr, c++].Value = Convert.ToDecimal(r["TongDiem"]);
                        string tt2 = S(r["TrangThai"]);
                        sl.Cells[rr, c].Value = tt2 == "V" ? "Vắng" : tt2 == "CT" ? "Cấm thi" : "";
                        rr++;
                    }
                    VuaCot(sl, 3, rr - 1, hl.Count);
                }
                return p.GetAsByteArray();
            }
        }
    }
}
