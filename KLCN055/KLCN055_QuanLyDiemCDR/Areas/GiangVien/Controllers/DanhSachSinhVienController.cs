using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;
using System.Web;
using System.Web.Mvc;
using KLCN055_QuanLyDiemCDR.Areas.GiangVien.Data.Repositories;
using KLCN055_QuanLyDiemCDR.Areas.GiangVien.Services;
using KLCN055_QuanLyDiemCDR.Helpers;
using KLCN055_QuanLyDiemCDR.Repositories;
using OfficeOpenXml;

namespace KLCN055_QuanLyDiemCDR.Areas.GiangVien.Controllers
{
    /// <summary>
    /// Xuất file danh sách sinh viên của lớp (in sẵn sinh viên hiện có, GV nhập thêm bên dưới)
    /// và import danh sách đó vào lớp học phần; sinh viên đã có trong lớp thì bỏ qua.
    /// File mẫu: App_Data/Templates/Template_DSSV.xlsx (tiêu đề dòng 10, dữ liệu từ dòng 11).
    /// </summary>
    public class DanhSachSinhVienController : GiangVienBaseController
    {
        private readonly IGiangVienService _gvSvc = new GiangVienService();
        private readonly DanhSachSinhVienRepository _repo = new DanhSachSinhVienRepository();

        private const int DONG_TIEU_DE = 10;
        private const int DONG_TOI_DA = 1001;
        private const int COT_STT = 1, COT_MSSV = 2, COT_HO_DEM = 3, COT_TEN = 4, COT_LOP = 5, COT_GHI_CHU = 6;

        private static string TemplatePath =>
            System.Web.Hosting.HostingEnvironment.MapPath("~/App_Data/Templates/Template_DSSV.xlsx");

        // EXPORT: tự điền Học kỳ / Tên môn / Giảng viên và in sẵn sinh viên đang có trong lớp
        public ActionResult XuatMau(int lopHocPhanId)
        {
            try
            {
                var lop = _gvSvc.LayLopVaKiemTraQuyen(lopHocPhanId, NguoiDungIdHienTai);
                if (!System.IO.File.Exists(TemplatePath))
                    throw new BusinessException("Thiếu file mẫu App_Data/Templates/Template_DSSV.xlsx trong project.");

                // "HK1 – 2024-2025"  →  "HK1 (2024 - 2025)"
                var parts = (lop.HocKyNamHoc ?? "").Split(new[] { '–' }, 2);
                string hk = parts[0].Trim();
                string nam = parts.Length > 1 ? parts[1].Trim().Replace("-", " - ").Replace("  ", " ") : "";
                string hocKy = nam.Length > 0 ? hk + " (" + nam + ")" : hk;

                string gv = Session["HoTen"] as string ?? "";
                var dsHienCo = _repo.LaySinhVienCuaLop(lopHocPhanId);

                using (var pkg = new ExcelPackage(new System.IO.FileInfo(TemplatePath)))
                {
                    var ws = pkg.Workbook.Worksheets[0];
                    ws.Cells["E4"].Value = "Học kỳ:  " + hocKy;
                    // Ô C6, C7 trong mẫu chỉ gộp C:D nên chữ dài bị cắt → gộp rộng đến F.
                    ws.Cells["C6:D6"].Merge = false; ws.Cells["C6:F6"].Merge = true;
                    ws.Cells["C7:D7"].Merge = false; ws.Cells["C7:F7"].Merge = true;
                    ws.Cells["C6"].Value = "Tên môn: " + lop.MaLopHP + " - " + lop.TenMonHoc;
                    ws.Cells["C7"].Value = "Giảng viên: " + gv;

                    // In sẵn sinh viên đang có trong lớp (từ dòng 11)
                    int dong = DONG_TIEU_DE + 1;
                    int stt = 1;
                    foreach (var sv in dsHienCo)
                    {
                        if (dong > DONG_TOI_DA) break;
                        ws.Cells[dong, COT_STT].Value = stt++;
                        ws.Cells[dong, COT_MSSV].Style.Numberformat.Format = "@";   // giữ nguyên số 0 đầu
                        ws.Cells[dong, COT_MSSV].Value = sv.MaSV;
                        ws.Cells[dong, COT_HO_DEM].Value = sv.HoLot;
                        ws.Cells[dong, COT_TEN].Value = sv.Ten;
                        ws.Cells[dong, COT_LOP].Value = sv.Lop;
                        ws.Cells[dong, COT_GHI_CHU].Value = "Đã có trong lớp";
                        dong++;
                    }

                    return File(pkg.GetAsByteArray(),
                        "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
                        "DanhSachSinhVien_" + lop.MaLopHP + ".xlsx");
                }
            }
            catch (BusinessException ex)
            {
                TempData["Loi"] = ex.Message;
                return RedirectToAction("Index", "GiangVien", new { area = "GiangVien" });
            }
            catch (Exception ex)
            {
                LogHeThong.GhiLoi(ex, "DSSV_XuatMau");
                TempData["Loi"] = "Lỗi hệ thống khi xuất file mẫu. Vui lòng thử lại.";
                return RedirectToAction("Index", "GiangVien", new { area = "GiangVien" });
            }
        }

        // IMPORT: đọc MSSV / Họ đệm / Tên / Lớp học; sinh viên đã có trong lớp thì bỏ qua
        [HttpPost]
        public JsonResult Import(int lopHocPhanId, HttpPostedFileBase file)
        {
            try
            {
                var lop = _gvSvc.LayLopVaKiemTraQuyen(lopHocPhanId, NguoiDungIdHienTai);
                if (file == null || file.ContentLength == 0)
                    return Json(new { success = false, message = "Chưa chọn file Excel." });
                if (!(file.FileName ?? "").EndsWith(".xlsx", StringComparison.OrdinalIgnoreCase))
                    return Json(new { success = false, message = "Chỉ hỗ trợ file .xlsx." });
                if (file.ContentLength > 5 * 1024 * 1024)
                    return Json(new { success = false, message = "File quá lớn (tối đa 5 MB)." });

                var dong = new List<DongSinhVienImport>();
                var loi = new List<string>();
                var daThay = new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase);

                using (var pkg = new ExcelPackage(file.InputStream))
                {
                    var ws = pkg.Workbook.Worksheets.Count > 0 ? pkg.Workbook.Worksheets[0] : null;
                    if (ws == null || ws.Dimension == null)
                        return Json(new { success = false, message = "File Excel không có dữ liệu." });

                    // Tìm dòng tiêu đề theo chữ "MSSV"; các cột còn lại nhận theo tên cột, nên file danh sách của trường dùng được ngay
                    int dongTD, cMa, cHo, cTen, cHoTen, cLop;
                    if (!TimTieuDe(ws, out dongTD, out cMa, out cHo, out cTen, out cHoTen, out cLop))
                        return Json(new { success = false, message = "Không tìm thấy dòng tiêu đề. File cần có cột \"MSSV\" và cột \"Họ tên\" (hoặc \"Họ đệm\" + \"Tên\"); cột \"Lớp\" nếu có sẽ được lưu kèm." });

                    int cuoi = Math.Min(ws.Dimension.End.Row, dongTD + DONG_TOI_DA);
                    for (int r = dongTD + 1; r <= cuoi; r++)
                    {
                        string ma = Chuan(ws.Cells[r, cMa].Text);
                        string ho, ten;
                        if (cTen > 0)
                        {
                            ten = Chuan(ws.Cells[r, cTen].Text);
                            ho = cHo > 0 ? Chuan(ws.Cells[r, cHo].Text) : "";
                        }
                        else
                        {
                            // Cột "Họ tên" gộp: từ cuối là Tên, phần trước là Họ đệm
                            string hoTen = Chuan(ws.Cells[r, cHoTen].Text);
                            int k = hoTen.LastIndexOf(' ');
                            ho = k > 0 ? hoTen.Substring(0, k) : "";
                            ten = k > 0 ? hoTen.Substring(k + 1) : hoTen;
                        }
                        string lopSv = cLop > 0 ? Chuan(ws.Cells[r, cLop].Text) : "";

                        if (ma == "" && ho == "" && ten == "") continue;   // dòng trống
                        // Hết bảng: phần chân trang của file trường ("Nhận xét:", ngày ký...) có chữ ở cột MSSV nhưng không có họ tên
                        if (ho == "" && ten == "" && !Regex.IsMatch(ma, @"\d")) break;

                        if (ma == "") { loi.Add("Dòng " + r + ": thiếu MSSV."); continue; }
                        if (!Regex.IsMatch(ma, @"^\d{10}$"))
                        { loi.Add("Dòng " + r + ": MSSV \"" + ma + "\" không hợp lệ (phải gồm đúng 10 chữ số)."); continue; }
                        if (ten == "") { loi.Add("Dòng " + r + ": thiếu Tên (MSSV " + ma + ")."); continue; }
                        if (ho.Length > 100 || ten.Length > 50 || lopSv.Length > 20)
                        { loi.Add("Dòng " + r + ": Họ đệm/Tên/Lớp học quá dài."); continue; }

                        int dongTruoc;
                        if (daThay.TryGetValue(ma, out dongTruoc))
                        { loi.Add("Dòng " + r + ": MSSV " + ma + " bị trùng với dòng " + dongTruoc + " trong file."); continue; }
                        daThay[ma] = r;

                        dong.Add(new DongSinhVienImport
                        {
                            SoDong = r,
                            MaSV = ma,
                            HoLot = ho == "" ? null : ho,
                            Ten = ten,
                            Lop = lopSv == "" ? null : lopSv
                        });
                    }
                }

                if (loi.Count > 0)
                    return Json(new
                    {
                        success = false,
                        message = "File có " + loi.Count + " lỗi, chưa import sinh viên nào:\n" +
                                  string.Join("\n", loi.Take(15)) + (loi.Count > 15 ? "\n…" : "")
                    });
                if (dong.Count == 0)
                    return Json(new { success = false, message = "File không có dòng sinh viên nào bên dưới dòng tiêu đề." });

                var kq = _repo.ImportVaoLop(lopHocPhanId, dong);

                string msg;
                if (kq.DangKyMoi == 0)
                {
                    msg = "Không có sinh viên mới để thêm. Cả " + kq.DaCoTrongLop
                        + " sinh viên trong file đều đã có trong lớp " + lop.MaLopHP + " (không thêm lại).";
                }
                else
                {
                    msg = "Đã thêm " + kq.DangKyMoi + " sinh viên vào lớp " + lop.MaLopHP + "."
                        + (kq.DaCoTrongLop > 0 ? "\nBỏ qua " + kq.DaCoTrongLop + " sinh viên đã có sẵn trong lớp (không thêm lại)." : "")
                        + (kq.SinhVienMoi > 0 ? "\nTạo mới " + kq.SinhVienMoi + " hồ sơ sinh viên." : "");
                }
                if (kq.CanhBao.Count > 0)
                    msg += "\n\nLưu ý (" + kq.CanhBao.Count + "):\n" + string.Join("\n", kq.CanhBao.Take(15))
                         + (kq.CanhBao.Count > 15 ? "\n…" : "");
                return Json(new { success = true, message = msg, soMoi = kq.DangKyMoi });
            }
            catch (BusinessException ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
            catch (Exception ex)
            {
                LogHeThong.GhiLoi(ex, "DSSV_Import");
                return Json(new { success = false, message = "Lỗi hệ thống khi import. Vui lòng thử lại." });
            }
        }

        // Tìm dòng tiêu đề (trong 30 dòng đầu) có ô "MSSV"; trả vị trí các cột (0 = không có)
        private static bool TimTieuDe(ExcelWorksheet ws, out int dong, out int cMa, out int cHo, out int cTen, out int cHoTen, out int cLop)
        {
            dong = cMa = cHo = cTen = cHoTen = cLop = 0;
            int maxR = Math.Min(ws.Dimension.End.Row, 30), maxC = Math.Min(ws.Dimension.End.Column, 30);
            for (int r = 1; r <= maxR; r++)
            {
                int ma = 0, ho = 0, ten = 0, hoTen = 0, lop = 0;
                for (int c = 1; c <= maxC; c++)
                {
                    string h = Chuan(ws.Cells[r, c].Text).ToLowerInvariant();
                    if (h == "") continue;
                    if (h == "mssv" || h == "mã sv" || h == "mã sinh viên" || h == "masv") ma = c;
                    else if (h == "tên") ten = c;
                    else if (h.Contains("họ và tên") || h.Contains("họ tên") || h.Contains("họ & tên")) hoTen = c;
                    else if (h == "họ" || h.StartsWith("họ đệm") || h.StartsWith("họ lót")) ho = c;
                    else if (h.StartsWith("lớp")) lop = c;
                }
                if (ma > 0 && (ten > 0 || hoTen > 0))
                { dong = r; cMa = ma; cHo = ho; cTen = ten; cHoTen = hoTen; cLop = lop; return true; }
            }
            return false;
        }

        // Cắt khoảng trắng đầu/cuối và gộp khoảng trắng liên tiếp
        private static string Chuan(string s) =>
            string.IsNullOrWhiteSpace(s) ? "" : Regex.Replace(s.Trim(), @"\s+", " ");
    }
}