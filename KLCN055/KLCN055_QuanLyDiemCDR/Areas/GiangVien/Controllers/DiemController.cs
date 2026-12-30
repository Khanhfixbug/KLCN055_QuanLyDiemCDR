using KLCN055_QuanLyDiemCDR.Areas.GiangVien.Data.DTOs;
using KLCN055_QuanLyDiemCDR.Areas.GiangVien.Services;
using KLCN055_QuanLyDiemCDR.Repositories;
using OfficeOpenXml;
using OfficeOpenXml.DataValidation;
using OfficeOpenXml.Style;
using KLCN055_QuanLyDiemCDR.Helpers;
using KLCN055_QuanLyDiemCDR.Data;
using KLCN055_QuanLyDiemCDR.Areas.CNHP.Data.DTOs;
using System.Globalization;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using System.Transactions;
using System.Web;
using System.Web.Mvc;

namespace KLCN055_QuanLyDiemCDR.Areas.GiangVien.Controllers
{
    public class DiemController : GiangVienBaseController
    {
        private readonly IDiemService _svc = new DiemService();
        private readonly IGiangVienService _gvSvc = new GiangVienService();

        private static string TemplatePath =>
            System.Web.Hosting.HostingEnvironment.MapPath("~/App_Data/Templates/Templates_HocPhan.xlsx");

        private const string SH_MAP = "_MAP";

        private sealed class CloInfo
        {
            public string Ma;
            public string PLO;
            public string Muc;
            public int Nguong;
            public string MoTa;
        }

        // TRẠNG THÁI DÙNG CHUNG TRONG 1 LẦN XUẤT (request-scoped)
        private List<Dictionary<string, int>> _ktClo = new List<Dictionary<string, int>>();
        private List<Tuple<string, int, int>> _ktLienKet = new List<Tuple<string, int, int>>();
        private List<CauTrucDiemDTO> _baiKT = new List<CauTrucDiemDTO>();
        private string _aSheet = ""; private int _aFirst = 0; private int _aGpaCol = 0;
        private int _bFirst = 0; private List<int> _bCols = new List<int>();
        private string _inSheet = ""; private int _inFirst = 0; private List<int> _inCols = new List<int>();

        // =====================================================================
        // 1. MÀN HÌNH NHẬP ĐIỂM TRÊN WEB
        // =====================================================================
        public ActionResult NhapDiem(int lopHocPhanId)
        {
            try
            {
                ViewBag.Lop = _gvSvc.LayLopVaKiemTraQuyen(lopHocPhanId, NguoiDungIdHienTai);
                return View();
            }
            catch (BusinessException ex)
            {
                TempData["Loi"] = ex.Message;
                return RedirectToAction("Index", "GiangVien");
            }
        }

        // =====================================================================
        // 2. MÀN HÌNH XEM RUBRIC LỚP (chỉ đọc)
        // =====================================================================
        public ActionResult ThietKeTemplate(int lopHocPhanId)
        {
            try
            {
                ViewBag.Lop = _gvSvc.LayLopVaKiemTraQuyen(lopHocPhanId, NguoiDungIdHienTai);
                return View();
            }
            catch (BusinessException ex)
            {
                TempData["Loi"] = ex.Message;
                return RedirectToAction("Index", "GiangVien");
            }
        }

        // =====================================================================
        // 3. JSON: TRỌN BẢNG ĐIỂM
        // =====================================================================
        public JsonResult LayBangDiem(int lopHocPhanId)
        {
            try
            {
                return Json(new { success = true, data = _svc.LayBangDiem(lopHocPhanId, NguoiDungIdHienTai) },
                            JsonRequestBehavior.AllowGet);
            }
            catch (BusinessException ex) { return ThatBai(ex.Message); }
        }

        // =====================================================================
        // 4. JSON: CHỈ RUBRIC
        // =====================================================================
        public JsonResult LayCauTrucLop(int lopHocPhanId)
        {
            try
            {
                return Json(new { success = true, data = _svc.LayBangDiem(lopHocPhanId, NguoiDungIdHienTai).CauTruc },
                            JsonRequestBehavior.AllowGet);
            }
            catch (BusinessException ex) { return ThatBai(ex.Message); }
        }

        // =====================================================================
        // 5. JSON: LƯU 1 SINH VIÊN
        // =====================================================================
        [HttpPost]
        public JsonResult LuuDiem(LuuDiemRequest dto)
        {
            try
            {
                if (dto == null || dto.LopHocPhanId <= 0 || dto.SinhVienId <= 0)
                    return ThatBai("Dữ liệu điểm không hợp lệ.");
                _svc.Luu(dto, NguoiDungIdHienTai);
                return Json(new { success = true, message = "Đã lưu điểm." });
            }
            catch (BusinessException ex) { return ThatBai(ex.Message); }
        }

        // =====================================================================
        // 6. JSON: LƯU NHIỀU SINH VIÊN
        // =====================================================================
        [HttpPost]
        public JsonResult LuuNhieuDiem(List<LuuDiemRequest> ds)
        {
            try
            {
                if (ds == null || ds.Count == 0)
                    return ThatBai("Danh sách điểm rỗng.");

                // Repository đã gói toàn bộ trong một SqlTransaction (lỗi giữa chừng thì rollback hết)
                _svc.LuuNhieuDiem(ds, NguoiDungIdHienTai);
                return Json(new { success = true, message = $"Đã lưu điểm {ds.Count} sinh viên." });
            }
            catch (BusinessException ex) { return ThatBai(ex.Message); }
            catch (Exception ex) { return ThatBai("Lỗi hệ thống: " + ex.Message); }
        }

        // =====================================================================
        // 7. JSON: CHỐT ĐIỂM GỬI CNHP TỔNG HỢP
        // =====================================================================
        [HttpPost]
        public JsonResult ChotDiem(int lopHocPhanId)
        {
            try
            {
                _svc.ChotDiemGuiTBM(lopHocPhanId, NguoiDungIdHienTai);
                return Json(new { success = true, message = "Đã chốt điểm và gửi CNHP tổng hợp." });
            }
            catch (BusinessException ex) { return ThatBai(ex.Message); }
        }

        /// <summary>GV xin mở lại nhập điểm (lớp đã chốt, CNHP chưa tổng hợp).</summary>
        [HttpPost]
        public JsonResult XinMoLai(int lopHocPhanId, string lyDo)
        {
            try
            {
                _svc.XinMoLaiNhapDiem(lopHocPhanId, NguoiDungIdHienTai, lyDo);
                return Json(new { success = true, message = "Đã gửi yêu cầu mở lại nhập điểm, chờ CNHP duyệt." });
            }
            catch (BusinessException ex) { return ThatBai(ex.Message); }
        }

        // =====================================================================
        // 8. XUẤT & NHẬP EXCEL THEO MẪU (ExcelTokenEngine, có sheet PLO)
        // =====================================================================
        public ActionResult XuatExcel(int lopHocPhanId)
        {
            try
            {
                var lop = _gvSvc.LayLopVaKiemTraQuyen(lopHocPhanId, NguoiDungIdHienTai);
                var bang = _svc.LayBangDiem(lopHocPhanId, NguoiDungIdHienTai);
                var gvName = Session["HoTen"] as string ?? "";

                if (!System.IO.File.Exists(TemplatePath))
                    throw new BusinessException("Thiếu file mẫu App_Data/Templates/Templates_HocPhan.xlsx trong project.");

                var parts = (lop.HocKyNamHoc ?? "").Split(new[] { '–', '-' }, StringSplitOptions.RemoveEmptyEntries);
                var hocKy = parts.Length > 0 ? parts[0].Trim() : "";
                var namHoc = parts.Length > 1 ? parts[1].Trim() : "";

                var dsSV = bang.SinhViens ?? new List<SinhVienLopDTO>();
                int n = dsSV.Count;

                var diemCLO = _svc.LayDiemCLOTheoSV(lopHocPhanId);

                var allTC = bang.CauTruc.SelectMany(b => b.TieuChi ?? new List<TieuChiDiemDTO>()).ToList();
                var baiKT = bang.CauTruc.Where(b => !(b.LoaiBaiKiemTra ?? "").Equals("ChuyenCan", StringComparison.OrdinalIgnoreCase)).ToList();
                var baiCC = bang.CauTruc.FirstOrDefault(b => (b.LoaiBaiKiemTra ?? "").Equals("ChuyenCan", StringComparison.OrdinalIgnoreCase));
                int soBaiKT = baiKT.Count;

                var clos = (bang.DanhSachCLO ?? new List<CLOSimpleDTO>())
    .Where(c => !string.IsNullOrEmpty(c.MaCLO))
    .Select(c =>
    {
        // Mức năng lực lấy từ CLO: ký hiệu ma trận (P3, C3...) nếu có, không thì số mức
        return new CloInfo
        {
            Ma = c.MaCLO,
            MoTa = c.MoTa ?? "",
            PLO = c.MaPLO ?? "",
            Muc = !string.IsNullOrWhiteSpace(c.MucDo) ? c.MucDo.Trim() : (c.MucNangLuc.HasValue ? ("C" + c.MucNangLuc.Value) : ""),
            Nguong = allTC.FirstOrDefault(t => t.MaCLO == c.MaCLO)?.NguongDatPhanTram ?? 40
        };
    }).ToList();
                int m = clos.Count;

                // --- TÍNH THỐNG KÊ CHO 5B_IN ---
                int soDatGPA = 0, soDatCDR = 0;
                foreach (var sv in dsSV)
                {
                    var sc = bang.DS?.FirstOrDefault(x => x.SinhVienId == sv.SinhVienId);
                    var gpa = TinhGPA(sc, bang.CauTruc);
                    if (gpa != null && gpa.Value >= 5) soDatGPA++;

                    bool datCDR = true;
                    if (clos.Count > 0 && diemCLO.TryGetValue(sv.SinhVienId, out var cloDict))
                    {
                        foreach (var cl in clos)
                        {
                            if (cloDict.TryGetValue(cl.Ma, out var d) && d != null)
                            {
                                if (d.Value < (cl.Nguong / 10m)) { datCDR = false; break; }
                            }
                            else { datCDR = false; break; }
                        }
                    }
                    else datCDR = false;
                    if (datCDR && clos.Count > 0) soDatCDR++;
                }

                // RESET TRẠNG THÁI CHO LẦN XUẤT NÀY
                _baiKT = baiKT;
                _ktClo = new List<Dictionary<string, int>>();
                _ktLienKet = new List<Tuple<string, int, int>>();
                _aSheet = ""; _aFirst = 0; _aGpaCol = 0;
                _bFirst = 0; _bCols = new List<int>();
                _inSheet = ""; _inFirst = 0; _inCols = new List<int>();

                using (var engine = new ExcelTokenEngine(TemplatePath))
                {
                    // BƯỚC 1: PRE-COPY KTL SHEETS
                    for (int i = 1; i < soBaiKT; i++)
                    {
                        string shMoi = "03B_CĐR KTL" + (i + 1);
                        if (engine.GetWorksheet(shMoi) == null)
                            engine.CopySheet("03B_CĐR KTL1", shMoi);
                    }

                    // BƯỚC 2: THAY TOKEN ĐƠN TRÊN TOÀN WORKBOOK
                    engine.ReplaceSimpleTokens(new Dictionary<string, string>
                    {
                        { "TenMonHoc", lop.TenMonHoc }, { "HocKy", hocKy }, { "NamHoc", namHoc },
                        { "MaLopHP", lop.MaLopHP }, { "SoTinChi", lop.SoTinChi.ToString() },
                        { "GiangVien", gvName }, { "TenLop", lop.MaLopHP }, { "Phong", "" },
                        { "Nganh", "CÔNG NGHỆ THÔNG TIN" }, { "Khoa", "Công nghệ Thông tin" },
                        { "TongSV", n.ToString() },
                        { "SoSVGPA", soDatGPA.ToString() },
                        { "SoSVCDR", soDatCDR.ToString() }
                    });

                    // BƯỚC 3: 02_CĐR (KẾ HOẠCH ĐÁNH GIÁ)
                    var ws02 = engine.GetWorksheet("02_CĐR");
                    if (ws02 != null && m > 0)
                    {
                        int rK = TimDong(ws02, "{{CLO_Ma}}");
                        if (rK > 0)
                        {
                            for (int i = 1; i < m; i++) engine.InsertRowWithFormat(ws02.Name, rK + i - 1, rK);
                            for (int i = 0; i < m; i++)
                            {
                                int row = rK + i; var cl = clos[i];
                                var pp = string.Join(" / ", baiKT.Where(b => b.TieuChi != null && b.TieuChi.Any(t => t.MaCLO == cl.Ma)).Select(b => b.TenBaiKiemTra));
                                var rb = string.Join(" / ", baiKT.Select((b, ix) => b.TieuChi != null && b.TieuChi.Any(t => t.MaCLO == cl.Ma) ? ("R" + (ix + 1)) : null).Where(s => s != null));
                                Gan(ws02, row, 1, "{{CLO_Ma}}", cl.Ma);
                                Gan(ws02, row, 2, "{{CLO_MoTa}}", cl.MoTa);
                                Gan(ws02, row, 3, "{{CLO_Muc}}", cl.Muc);
                                Gan(ws02, row, 4, "{{CLO_PP}}", pp);
                                Gan(ws02, row, 5, "{{CLO_Rubric}}", rb);
                                Gan(ws02, row, 6, "{{CLO_ThoiDiem}}", "Cuối học kỳ");
                            }
                        }
                    }

                    // BƯỚC 4: RUBRIC KTL1/2/3
                    var mapRows = new List<Tuple<int, int, string, int>>();

                    for (int bIdx = 0; bIdx < soBaiKT; bIdx++)
                    {
                        string sh = "03B_CĐR KTL" + (bIdx + 1);
                        var ws = engine.GetWorksheet(sh);
                        if (ws == null) continue;
                        var bai = baiKT[bIdx];
                        int soTC = bai.TieuChi != null ? bai.TieuChi.Count : 0;
                        int rSV = TimDong(ws, "{{SV_MaSV}}");
                        if (rSV <= 0) continue;

                        int cTenBai = ViTriToken(ws, "{{TenBai}}").Select(p => p.Item2).FirstOrDefault();

                        ThayTokenSheet(ws, "{{TenBai}}", bai.TenBaiKiemTra);
                        ThayTokenSheet(ws, "{{TyLeBai}}", bai.TiLePhanTram + "%");

                        // Chèn cột tiêu chí
                        int cTC0 = LayCols(ws, rSV, "{{TC_Diem}}").FirstOrDefault();
                        if (cTC0 > 0) for (int j = 1; j < soTC; j++) engine.InsertColumnWithFormat(ws.Name, cTC0 + j - 1, cTC0);
                        for (int i = 1; i < n; i++) engine.InsertRowWithFormat(ws.Name, rSV + i - 1, rSV);

                        var colsTC = LayCols(ws, rSV, "{{TC_Diem}}");
                        int cTong = LayCols(ws, rSV, "{{SV_Tong}}").FirstOrDefault();
                        if (cTong > 0 && colsTC.Count > 0)
                            for (int c = colsTC.Max() + 1; c < cTong; c++)
                                ws.Column(c).Hidden = true;
                        // MỞ RỘNG CỘT CLO THEO SỐ CLO RIÊNG BIỆT CỦA BÀI
                        var cloCuaBai = bai.TieuChi.Where(t => !string.IsNullOrEmpty(t.MaCLO))
                                                   .Select(t => t.MaCLO).Distinct().ToList();
                        int cTB0 = LayCols(ws, rSV, "{{CLO_TB_Diem}}").FirstOrDefault();
                        if (cTB0 > 0) for (int j = 1; j < cloCuaBai.Count; j++)
                                engine.InsertColumnWithFormat(ws.Name, cTB0 + j - 1, cTB0);
                        var colsTB = LayCols(ws, rSV, "{{CLO_TB_Diem}}");

                        // Điền header tiêu chí + ghi mapRows
                        for (int j = 0; j < soTC && j < colsTC.Count; j++)
                        {
                            int col = colsTC[j]; var tc = bai.TieuChi[j];
                            Gan(ws, rSV - 4, col, "{{TC_Nhom}}", tc.MaCLO ?? "");
                            Gan(ws, rSV - 3, col, "{{TC_Ten}}", tc.TenTieuChi);
                            Gan(ws, rSV - 2, col, "{{TC_CLO}}", tc.MaCLO ?? "");
                            Gan(ws, rSV - 1, col, "{{TC_Max}}", tc.DiemToiDa);
                            mapRows.Add(Tuple.Create(bai.BaiKiemTraId, tc.TieuChiId, ws.Name, col));
                        }
                        if (cTong > 0) Gan(ws, rSV - 1, cTong, "{{TongMax}}", bai.TieuChi.Sum(t => t.DiemToiDa));

                        // HEADER CỘT CLO: MA CLO + TỔNG ĐIỂM THÔ (KHÔNG PHẢI 10)
                        var mapClo = new Dictionary<string, int>();
                        for (int j = 0; j < colsTB.Count && j < cloCuaBai.Count; j++)
                        {
                            int col = colsTB[j]; string ma = cloCuaBai[j];
                            Gan(ws, rSV - 2, col, "{{CLO_TB_Ma}}", ma);
                            Gan(ws, rSV - 1, col, "{{CLO_TB_Max}}", bai.TieuChi.Where(t => t.MaCLO == ma).Sum(t => t.DiemToiDa));
                            mapClo[ma] = col;
                        }
                        _ktClo.Add(mapClo);

                        // Điền SV + công thức TỔNG (thang 10) + công thức CLO (TỔNG THÔ)
                        var rowsSV = LayRows(ws, "{{SV_MaSV}}");
                        for (int i = 0; i < rowsSV.Count && i < n; i++)
                        {
                            int row = rowsSV[i]; var sv = dsSV[i];
                            var sc = bang.DS?.Find(x => x.SinhVienId == sv.SinhVienId);
                            Gan(ws, row, LayCols(ws, row, "{{SV_STT}}").FirstOrDefault(), "{{SV_STT}}", i + 1);
                            Gan(ws, row, LayCols(ws, row, "{{SV_MaSV}}").FirstOrDefault(), "{{SV_MaSV}}", sv.MaSV);
                            var ht = TachHoTen(sv.HoTen);
                            Gan(ws, row, LayCols(ws, row, "{{SV_Ho}}").FirstOrDefault(), "{{SV_Ho}}", ht.ho);
                            Gan(ws, row, LayCols(ws, row, "{{SV_Ten}}").FirstOrDefault(), "{{SV_Ten}}", ht.ten);
                            Gan(ws, row, LayCols(ws, row, "{{SV_Lop}}").FirstOrDefault(), "{{SV_Lop}}", lop.MaLopHP);

                            // Điểm tiêu chí (nhập tay)
                            for (int j = 0; j < soTC && j < colsTC.Count; j++)
                            {
                                var d = sc?.ChiTiet?.Find(x => x.TieuChiId == bai.TieuChi[j].TieuChiId);
                                if (d?.DiemDat != null) ws.Cells[row, colsTC[j]].Value = d.DiemDat.Value;
                                else ws.Cells[row, colsTC[j]].Value = null;
                            }

                            // CÔNG THỨC TỔNG THANG 10
                            if (cTong > 0 && soTC > 0 && colsTC.Count > 0)
                            {
                                string sumDiem = string.Join("+", colsTC.Select(c => ColLetter(c) + row));
                                string sumMax = string.Join("+", colsTC.Select(c => ColLetter(c) + "$" + (rSV - 1)));
                                ws.Cells[row, cTong].Formula = "ROUND((" + sumDiem + ")/(" + sumMax + ")*10,2)";
                            }

                            // Ô CLO = CÔNG THỨC TỔNG THÔ (VD: =F6 hoặc =F6+G6)
                            foreach (var kv in mapClo)
                            {
                                var colsCuaClo = new List<int>();
                                for (int j = 0; j < soTC && j < colsTC.Count; j++)
                                    if (bai.TieuChi[j].MaCLO == kv.Key) colsCuaClo.Add(colsTC[j]);
                                if (colsCuaClo.Count > 0)
                                    ws.Cells[row, kv.Value].Formula = "=" + string.Join("+", colsCuaClo.Select(c => ColLetter(c) + row));
                            }
                        }

                        // Lưu vị trí để 03A/03B link
                        if (rowsSV.Count > 0 && cTong > 0)
                            _ktLienKet.Add(Tuple.Create(ws.Name, rowsSV[0], cTong));

                        // Dọn đẹp sheet KTL
                        ws.Row(1).Hidden = true;
                        if (cTenBai > 0) ws.Column(cTenBai).Hidden = true;
                        AnColTrong(ws);
                        XoaDongThua(ws, rowsSV.Count > 0 ? rowsSV[rowsSV.Count - 1] : rSV);
                    }

                    // BƯỚC 5: 03A_CĐR
                    var wsA = engine.GetWorksheet("03A_CĐR");
                    if (wsA != null)
                    {
                        int rSV = TimDong(wsA, "{{SV_MaSV}}");
                        if (rSV > 0)
                        {
                            int cKT0 = LayCols(wsA, rSV, "{{KT_Diem}}").FirstOrDefault();
                            if (cKT0 > 0) for (int j = 1; j < soBaiKT; j++) engine.InsertColumnWithFormat(wsA.Name, cKT0 + j - 1, cKT0);
                            for (int i = 1; i < n; i++) engine.InsertRowWithFormat(wsA.Name, rSV + i - 1, rSV);

                            var colsCC = LayCols(wsA, rSV, "{{CC_Diem}}");
                            var colsKT = LayCols(wsA, rSV, "{{KT_Diem}}");
                            int cGPA = LayCols(wsA, rSV, "{{SV_GPA}}").FirstOrDefault();
                            int cGC = LayCols(wsA, rSV, "{{SV_GhiChu}}").FirstOrDefault();

                            if (colsCC.Count > 0)
                            {
                                int col = colsCC[0];
                                Gan(wsA, rSV - 2, col, "{{CC_Ten}}", baiCC?.TenBaiKiemTra ?? "Chuyên cần");
                                Gan(wsA, rSV - 1, col, "{{CC_TrongSo}}", (double)((baiCC?.TrongSoHieuDung ?? 0m) / 100m));
                                wsA.Cells[rSV - 1, col].Style.Numberformat.Format = "0%";
                            }
                            for (int j = 0; j < soBaiKT && j < colsKT.Count; j++)
                            {
                                int col = colsKT[j]; var bai = baiKT[j];
                                Gan(wsA, rSV - 2, col, "{{KT_Ten}}", bai.TenBaiKiemTra);
                                Gan(wsA, rSV - 1, col, "{{KT_TrongSo}}", (double)(bai.TrongSoHieuDung / 100m));
                                wsA.Cells[rSV - 1, col].Style.Numberformat.Format = "0%";
                                for (int r = 1; r <= rSV - 3; r++) Gan(wsA, r, col, "{{KT_TenDoc}}", bai.TenBaiKiemTra);
                            }

                            var rowsSV = LayRows(wsA, "{{SV_MaSV}}");
                            for (int i = 0; i < rowsSV.Count && i < n; i++)
                            {
                                int row = rowsSV[i]; var sv = dsSV[i];
                                Gan(wsA, row, LayCols(wsA, row, "{{SV_STT}}").FirstOrDefault(), "{{SV_STT}}", i + 1);
                                Gan(wsA, row, LayCols(wsA, row, "{{SV_MaSV}}").FirstOrDefault(), "{{SV_MaSV}}", sv.MaSV);
                                var ht = TachHoTen(sv.HoTen);
                                Gan(wsA, row, LayCols(wsA, row, "{{SV_Ho}}").FirstOrDefault(), "{{SV_Ho}}", ht.ho);
                                Gan(wsA, row, LayCols(wsA, row, "{{SV_Ten}}").FirstOrDefault(), "{{SV_Ten}}", ht.ten);
                                Gan(wsA, row, LayCols(wsA, row, "{{SV_Lop}}").FirstOrDefault(), "{{SV_Lop}}", lop.MaLopHP);

                                if (colsCC.Count > 0) { var p = QuyDoi10(bang.DS?.Find(x => x.SinhVienId == sv.SinhVienId), baiCC); if (p != null) wsA.Cells[row, colsCC[0]].Value = p.Value; }

                                // CÔNG THỨC LINK ĐIỂM TỪ KTL
                                for (int j = 0; j < soBaiKT && j < colsKT.Count && j < _ktLienKet.Count; j++)
                                {
                                    var lk = _ktLienKet[j];
                                    wsA.Cells[row, colsKT[j]].Formula = "='" + lk.Item1 + "'!" + ColLetter(lk.Item3) + (lk.Item2 + i);
                                }

                                // CÔNG THỨC TỰ ĐỘNG TÍNH GPA
                                if (cGPA > 0)
                                {
                                    var gParts = new List<string>();
                                    if (colsCC.Count > 0 && baiCC != null)
                                        gParts.Add(ColLetter(colsCC[0]) + row + "*" + (baiCC.TrongSoHieuDung / 100m).ToString(CultureInfo.InvariantCulture));
                                    for (int j = 0; j < soBaiKT && j < colsKT.Count; j++)
                                        gParts.Add(ColLetter(colsKT[j]) + row + "*" + (baiKT[j].TrongSoHieuDung / 100m).ToString(CultureInfo.InvariantCulture));
                                    if (gParts.Count > 0)
                                        wsA.Cells[row, cGPA].Formula = "ROUND(" + string.Join("+", gParts) + ",2)";
                                }

                                if (cGC > 0) wsA.Cells[row, cGC].Value = "";
                            }

                            // Lưu vị trí GPA bên 03A để 03B/5B link
                            if (rowsSV.Count > 0)
                            {
                                _aSheet = wsA.Name;
                                _aFirst = rowsSV[0];
                                _aGpaCol = cGPA;
                            }
                        }
                    }

                    // BƯỚC 6: MA TRẬN CLO & THỐNG KÊ (03B, DATA, 5B)
                    DienMaTranCLO(engine, "03B_CĐR", "{{CLO_Diem}}", clos, dsSV, bang, lop, diemCLO, n,
                        headerTen: "Điểm quá trình", headerNhom: "Tổng hợp CLO", coGPA: true);
                    DienDataCDR(engine, clos, dsSV, lop, diemCLO, n);

                    // Dọn DATA_CĐR
                    var wsData = engine.GetWorksheet("DATA_CĐR");
                    if (wsData != null)
                    {
                        wsData.Column(1).Width = 3;
                        wsData.Column(2).Width = 6;
                        wsData.Column(3).Width = 14;
                        wsData.Column(4).Width = 18;
                        wsData.Column(5).Width = 10;
                        wsData.Column(6).Width = 16;
                        AnColTrong(wsData);

                        int last = 0;
                        for (int r = 1; r <= (wsData.Dimension?.End.Row ?? 0); r++)
                        {
                            var v = wsData.Cells[r, 3].Value?.ToString()?.Trim() ?? "";
                            if (v.Length >= 6 && v.All(char.IsDigit)) last = r;
                        }
                        XoaDongThua(wsData, last);
                    }

                    Dien5B(engine, "5B_CĐR", clos, dsSV, bang, lop, diemCLO, n, thongKe: true, tongKet: false);
                    Dien5B(engine, "5B_CĐR_IN", clos, dsSV, bang, lop, diemCLO, n, thongKe: false, tongKet: true);
                    ThemSheetPLO(engine, clos, dsSV, lopHocPhanId);

                    // BƯỚC 7: THAY TOKEN TÊN BÀI / STT CLO
                    var tenBaiList = baiKT.Select(b => b.TenBaiKiemTra).ToList();
                    var nhomBaiList = baiKT.Select(b => b.TenNhom ?? "QUÁ TRÌNH").ToList();
                    var sttList = clos.Select((c, idx) => (idx + 1).ToString()).ToList();

                    var wsB = engine.GetWorksheet("03B_CĐR");
                    if (wsB != null)
                    {
                        MoRongVaThayToken(engine, wsB, "{{BAI_Ten}}", tenBaiList);
                        MoRongVaThayToken(engine, wsB, "{{BAI_Nhom}}", nhomBaiList);
                    }
                    var wsD = engine.GetWorksheet("DATA_CĐR");
                    if (wsD != null)
                    {
                        MoRongVaThayToken(engine, wsD, "{{BAI_Ten}}", tenBaiList);
                        MoRongVaThayToken(engine, wsD, "{{TB_BAI_Ten}}", tenBaiList);
                        MoRongVaThayToken(engine, wsD, "{{CLO_STT}}", sttList);
                        MoRongVaThayToken(engine, wsD, "{{TB_CLO_STT}}", sttList);
                    }

                    // BƯỚC 8: XÓA CỘT TOKEN SÓT
                    XoaColTokenSot(engine.GetWorksheet("03B_CĐR"), "{{CLO_Diem}}");
                    XoaColTokenSot(engine.GetWorksheet("03B_CĐR"), "{{CLO_PLO}}");
                    XoaColTokenSot(engine.GetWorksheet("DATA_CĐR"), "{{CLO_Diem10}}");
                    XoaColTokenSot(engine.GetWorksheet("DATA_CĐR"), "{{TB_CLO_Diem}}");

                    // BƯỚC 9: AUTOFIT COLUMNS
                    foreach (var shTen in new[] { "03B_CĐR", "03A_CĐR", "5B_CĐR", "5B_CĐR_IN" })
                    {
                        var w = engine.GetWorksheet(shTen);
                        if (w != null && w.Dimension != null)
                        {
                            try { w.Cells[w.Dimension.Start.Row, 1, w.Dimension.End.Row, w.Dimension.End.Column].AutoFitColumns(6, 40); }
                            catch { }
                        }
                    }

                    // BƯỚC 10: GHI SHEET _MAP
                    var wsM = engine.GetWorksheet(SH_MAP);
                    if (wsM == null) wsM = engine.Workbook.Worksheets.Add(SH_MAP);
                    wsM.Cells.Clear();

                    // Cột 1-4: Map điểm
                    wsM.Cells[1, 1].Value = "BaiKiemTraId"; wsM.Cells[1, 2].Value = "TieuChiId";
                    wsM.Cells[1, 3].Value = "Sheet"; wsM.Cells[1, 4].Value = "Col";

                    // Cột 5-6: Thông tin lớp (Sửa lỗi TenLop không tồn tại trong DTO)
                    wsM.Cells[1, 5].Value = "MaLopHP";
                    wsM.Cells[2, 5].Value = lop.MaLopHP;
                    wsM.Cells[1, 6].Value = "TenMonHoc";
                    wsM.Cells[2, 6].Value = lop.TenMonHoc ?? lop.MaLopHP;

                    int rm = 2;
                    foreach (var mp in mapRows)
                    {
                        wsM.Cells[rm, 1].Value = mp.Item1;
                        wsM.Cells[rm, 2].Value = mp.Item2;
                        wsM.Cells[rm, 3].Value = mp.Item3;
                        wsM.Cells[rm, 4].Value = mp.Item4;
                        rm++;
                    }
                    engine.HideSheet(SH_MAP, true);

                    return File(engine.Save(),
                        "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
                        $"BangDiem_{lop.MaLopHP}_{DateTime.Now:yyyyMMdd_HHmm}.xlsx");
                }
            }
            catch (BusinessException ex)
            {
                TempData["Loi"] = ex.Message;
                return RedirectToAction("NhapDiem", new { lopHocPhanId });
            }
            catch (Exception ex)
            {
                LogHeThong.GhiLoi(ex, "Diem_XuatExcel");
                TempData["Loi"] = "Lỗi hệ thống khi xuất Excel. Vui lòng thử lại hoặc liên hệ quản trị.";
                return RedirectToAction("NhapDiem", new { lopHocPhanId });
            }
        }

        [HttpPost]
        public JsonResult NhapExcel(int lopHocPhanId, HttpPostedFileBase file)
        {
            try
            {
                System.Diagnostics.Debug.WriteLine($"[NhapExcel] Bắt đầu import cho lopHocPhanId={lopHocPhanId}");

                var lopHienTai = _gvSvc.LayLopVaKiemTraQuyen(lopHocPhanId, NguoiDungIdHienTai);
                if (lopHienTai == null) return Json(new { success = false, message = "Không tìm thấy thông tin lớp học phần." });
                if (file == null || file.ContentLength == 0) return Json(new { success = false, message = "Chưa chọn file Excel." });

                if (file.InputStream.CanSeek) file.InputStream.Position = 0;

                var bang = _svc.LayBangDiem(lopHocPhanId, NguoiDungIdHienTai);
                if (bang?.CauTruc == null) return Json(new { success = false, message = "Lớp học phần chưa có cấu trúc điểm." });

                var toiDa = new Dictionary<int, decimal>();
                foreach (var b in bang.CauTruc)
                    foreach (var t in b.TieuChi)
                        toiDa[t.TieuChiId] = t.DiemToiDa;

                var dsLuu = new List<LuuDiemRequest>();
                var loi = new List<string>();
                var seen = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

                using (var pkg = new ExcelPackage(file.InputStream))
                {
                    var wsM = pkg.Workbook.Worksheets[SH_MAP];
                    if (wsM == null || wsM.Dimension == null)
                        return Json(new { success = false, message = "File không phải bản do hệ thống xuất (thiếu sheet ẩn _MAP)." });

                    // 1. Kiểm tra Mã lớp (Hỗ trợ file mới 6 cột, bỏ qua nếu là file cũ 4 cột)
                    if (wsM.Dimension.End.Column >= 5)
                    {
                        var cellMaLop = wsM.Cells[2, 5].Value;
                        if (cellMaLop != null)
                        {
                            string maLopTrongFile = cellMaLop.ToString().Trim();
                            if (!string.IsNullOrEmpty(maLopTrongFile) &&
                                !string.Equals(maLopTrongFile, lopHienTai.MaLopHP, StringComparison.OrdinalIgnoreCase))
                            {
                                return Json(new { success = false, message = $"File Excel không thuộc lớp này!\nMã trong file: {maLopTrongFile}\nMã hiện tại: {lopHienTai.MaLopHP}" });
                            }
                        }
                    }
                    else
                    {
                        System.Diagnostics.Debug.WriteLine("[NhapExcel] Cảnh báo: File cũ chỉ có 4 cột trong _MAP, bỏ qua kiểm tra mã lớp.");
                    }

                    var mapCol = new Dictionary<string, Dictionary<int, int>>();
                    var mapBai = new Dictionary<string, int>();

                    for (int r = 2; r <= wsM.Dimension.End.Row; r++)
                    {
                        var v1 = wsM.Cells[r, 1].Value;
                        if (v1 == null) continue;

                        try
                        {
                            int bai = Convert.ToInt32(v1);
                            int tc = Convert.ToInt32(wsM.Cells[r, 2].Value);
                            string sh = wsM.Cells[r, 3].Value?.ToString()?.Trim() ?? "";
                            int col = Convert.ToInt32(wsM.Cells[r, 4].Value);

                            mapBai[sh] = bai;
                            if (!mapCol.TryGetValue(sh, out var d)) { d = new Dictionary<int, int>(); mapCol[sh] = d; }
                            d[tc] = col;
                        }
                        catch { }
                    }

                    foreach (var kvp in mapCol)
                    {
                        var ws = pkg.Workbook.Worksheets[kvp.Key];
                        if (ws == null) { loi.Add($"Thiếu sheet '{kvp.Key}'."); continue; }
                        if (!mapBai.TryGetValue(kvp.Key, out int baiId)) continue;

                        var bai = bang.CauTruc.Find(b => b.BaiKiemTraId == baiId);
                        if (bai == null) { loi.Add($"Sheet '{kvp.Key}': bài kiểm tra không thuộc lớp này."); continue; } if (bai.ThiTapTrung) continue; // điểm thi tập trung do BCN công bố, GV không nhập

                        int rBatDau = LayRows(ws, "{{SV_MaSV}}").FirstOrDefault();
                        if (rBatDau <= 0) rBatDau = 6;

                        int maxRow = ws.Dimension.End.Row;
                        if (maxRow > rBatDau + 200) maxRow = rBatDau + 200;

                        // QUAN TRỌNG: Reset seen cho từng sheet, không phải toàn bộ file
                        var seenInSheet = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

                        for (int r = rBatDau; r <= maxRow; r++)
                        {
                            try
                            {
                                var cellVal = ws.Cells[r, 2].Value;
                                string maSV = cellVal == null ? "" : cellVal.ToString().Trim();
                                if (string.IsNullOrEmpty(maSV)) continue;

                                // Kiểm tra trùng trong sheet hiện tại
                                if (!seenInSheet.Add(maSV))
                                {
                                    loi.Add($"Sheet '{kvp.Key}' dòng {r}: MSSV {maSV} bị trùng trong sheet này.");
                                    continue;
                                }

                                var sv = bang.SinhViens.Find(x => x.MaSV == maSV);
                                if (sv == null) { loi.Add($"Sheet '{kvp.Key}' dòng {r}: MSSV {maSV} không thuộc lớp này."); continue; }

                                var req = dsLuu.Find(x => x.SinhVienId == sv.SinhVienId);
                                if (req == null) { req = new LuuDiemRequest { LopHocPhanId = lopHocPhanId, SinhVienId = sv.SinhVienId }; dsLuu.Add(req); }

                                foreach (var c in kvp.Value)
                                {
                                    var cell = ws.Cells[r, c.Value];
                                    var v = string.IsNullOrEmpty(cell.Formula) ? cell.Value : cell.Text;
                                    if (v == null) continue;

                                    string strVal = v.ToString().Replace(",", ".").Trim();

                                    if (!decimal.TryParse(strVal, NumberStyles.Any, CultureInfo.InvariantCulture, out decimal diem))
                                    {
                                        if (!string.IsNullOrWhiteSpace(strVal) && strVal != "0")
                                        {
                                            loi.Add($"Sheet '{kvp.Key}' dòng {r}: Điểm không hợp lệ ('{strVal}'). Vui lòng kiểm tra lại.");
                                        }
                                        continue;
                                    }

                                    if (!bai.TieuChi.Exists(t => t.TieuChiId == c.Key)) continue; // _MAP bị sửa: tiêu chí không thuộc bài này
                                    if (diem < 0 || diem > toiDa[c.Key])
                                    {
                                        loi.Add($"Sheet '{kvp.Key}' dòng {r}: Điểm {diem} vượt ngưỡng 0–{toiDa[c.Key]:0.##}.");
                                        continue;
                                    }

                                    req.DiemThanhPhan.RemoveAll(x => x.TieuChiId == c.Key);
                                    req.DiemThanhPhan.Add(new DiemThanhPhanDTO { TieuChiId = c.Key, DiemDat = diem });
                                }
                            }
                            catch (Exception ex)
                            {
                                loi.Add($"Sheet '{kvp.Key}' dòng {r}: Lỗi xử lý - {ex.Message}");
                            }
                        }
                    }
                }

                if (loi.Count > 0)
                {
                    string errorMsg = string.Join("\n• ", loi.Take(5)); // Hiển thị rõ ràng từng lỗi trên 1 dòng
                    if (loi.Count > 5) errorMsg += $"\n• ... và {loi.Count - 5} lỗi khác.";
                    return Json(new { success = false, message = errorMsg });
                }

                if (dsLuu.Count == 0)
                {
                    return Json(new { success = false, message = "Không có dòng điểm hợp lệ nào trong file." });
                }

                try
                {
                    _svc.LuuNhieuDiem(dsLuu, NguoiDungIdHienTai);
                    return Json(new { success = true, message = $"Đã nhập điểm thành công cho {dsLuu.Count} sinh viên." });
                }
                catch (Exception ex)
                {
                    LogHeThong.GhiLoi(ex, "Diem_NhapExcel_LuuDB");
                    return Json(new { success = false, message = "Lỗi khi lưu điểm vào hệ thống: " + ex.Message });
                }
            }
            catch (Exception ex)
            {
                LogHeThong.GhiLoi(ex, "Diem_NhapExcel");
                return Json(new { success = false, message = "Lỗi hệ thống: " + ex.Message });
            }
        }

        // HELPER SINH CÔNG THỨC QUY ĐỔI CLO THANG 10
        private string Clo10Formula(string cloMa, int i)
        {
            var parts = new List<string>(); double wSum = 0;
            for (int b = 0; b < _baiKT.Count; b++)
            {
                if (b >= _ktClo.Count || b >= _ktLienKet.Count) break;
                if (!_ktClo[b].TryGetValue(cloMa, out int c)) continue;
                var lk = _ktLienKet[b];
                double w = (double)_baiKT[b].TrongSoHieuDung;
                string val = "'" + lk.Item1 + "'!" + ColLetter(c) + (lk.Item2 + i);
                string max = "'" + lk.Item1 + "'!" + ColLetter(c) + "$" + (lk.Item2 - 1);
                parts.Add("(" + val + "/" + max + "*10)*" + w.ToString(CultureInfo.InvariantCulture));
                wSum += w;
            }
            if (parts.Count == 0 || wSum <= 0) return null;
            return "=ROUND((" + string.Join("+", parts) + ")/" + wSum.ToString(CultureInfo.InvariantCulture) + ",2)";
        }

        // Helper tham chiếu ô CLO bên 03B (cho DATA/5B link)
        private string Ref03B(int j, int i, string bName)
            => (_bCols.Count > j && _bFirst > 0) ? "='" + bName + "'!" + ColLetter(_bCols[j]) + (_bFirst + i) : null;

        // 5. CÁC HÀM HỖ TRỢ EXCEL
        private void DienMaTranCLO(ExcelTokenEngine engine, string sh, string dataToken,
            List<CloInfo> clos, List<SinhVienLopDTO> dsSV, BangDiemLopDTO bang,
            GVLopHocPhanDTO lop, Dictionary<int, Dictionary<string, decimal?>> diemCLO, int n,
            string headerTen, string headerNhom, bool coGPA)
        {
            var ws = engine.GetWorksheet(sh); if (ws == null || clos.Count == 0) return;
            int rSV = TimDong(ws, "{{SV_MaSV}}"); if (rSV <= 0) return;
            int c0 = LayCols(ws, rSV, dataToken).FirstOrDefault(); if (c0 <= 0) return;
            for (int j = 1; j < clos.Count; j++) engine.InsertColumnWithFormat(sh, c0 + j - 1, c0);
            for (int i = 1; i < n; i++) engine.InsertRowWithFormat(sh, rSV + i - 1, rSV);

            var cols = LayCols(ws, rSV, dataToken);
            int cGPA = coGPA ? LayCols(ws, rSV, "{{BAI_GPA}}").FirstOrDefault() : -1;
            Gan(ws, rSV - 5, cols[0], "{{BAI_Ten}}", headerTen);
            Gan(ws, rSV - 4, cols[0], "{{BAI_Nhom}}", headerNhom);
            for (int j = 0; j < clos.Count && j < cols.Count; j++)
            {
                int col = cols[j]; var cl = clos[j];
                Gan(ws, rSV - 3, col, "{{CLO_PLO}}", cl.PLO);
                Gan(ws, rSV - 2, col, "{{CLO_Ma}}", cl.Ma);
                Gan(ws, rSV - 1, col, "{{CLO_Max}}", 10.0);
            }
            var rowsSV = LayRows(ws, "{{SV_MaSV}}");
            for (int i = 0; i < rowsSV.Count && i < n; i++)
            {
                int row = rowsSV[i]; var sv = dsSV[i];
                var sc = bang.DS?.Find(x => x.SinhVienId == sv.SinhVienId);
                Gan(ws, row, LayCols(ws, row, "{{SV_STT}}").FirstOrDefault(), "{{SV_STT}}", i + 1);
                Gan(ws, row, LayCols(ws, row, "{{SV_MaSV}}").FirstOrDefault(), "{{SV_MaSV}}", sv.MaSV);
                var ht = TachHoTen(sv.HoTen);
                Gan(ws, row, LayCols(ws, row, "{{SV_Ho}}").FirstOrDefault(), "{{SV_Ho}}", ht.ho);
                Gan(ws, row, LayCols(ws, row, "{{SV_Ten}}").FirstOrDefault(), "{{SV_Ten}}", ht.ten);
                Gan(ws, row, LayCols(ws, row, "{{SV_Lop}}").FirstOrDefault(), "{{SV_Lop}}", lop.MaLopHP);

                // CLO = CÔNG THỨC QUY ĐỔI TỪ TỔNG THÔ KTL
                for (int j = 0; j < clos.Count && j < cols.Count; j++)
                {
                    var f = Clo10Formula(clos[j].Ma, i);
                    if (f != null) ws.Cells[row, cols[j]].Formula = f;
                    else if (diemCLO.TryGetValue(sv.SinhVienId, out var mm) && mm.TryGetValue(clos[j].Ma, out var d) && d != null)
                        ws.Cells[row, cols[j]].Value = d.Value;
                }
                // GPA = LINK TỪ 03A
                if (cGPA > 0 && _aGpaCol > 0 && _aFirst > 0)
                    ws.Cells[row, cGPA].Formula = "='" + _aSheet + "'!" + ColLetter(_aGpaCol) + (_aFirst + i);
                else if (cGPA > 0)
                {
                    var g = TinhGPA(sc, bang.CauTruc);
                    if (g != null) ws.Cells[row, cGPA].Value = g.Value;
                }
            }
            // Lưu vị trí CLO bên 03B cho DATA/5B link
            if (rowsSV.Count > 0) { _bFirst = rowsSV[0]; _bCols = cols; }
        }

        private void DienDataCDR(ExcelTokenEngine engine, List<CloInfo> clos,
            List<SinhVienLopDTO> dsSV, GVLopHocPhanDTO lop,
            Dictionary<int, Dictionary<string, decimal?>> diemCLO, int n)
        {
            var ws = engine.GetWorksheet("DATA_CĐR"); if (ws == null || clos.Count == 0) return;
            int rSV = TimDong(ws, "{{SV_MaSV}}"); if (rSV <= 0) return;
            int c10 = LayCols(ws, rSV, "{{CLO_Diem10}}").FirstOrDefault(); if (c10 <= 0) return;
            for (int j = 1; j < clos.Count; j++) engine.InsertColumnWithFormat("DATA_CĐR", c10 + j - 1, c10);
            int cTB = LayCols(ws, rSV, "{{TB_CLO_Diem}}").FirstOrDefault();
            if (cTB > 0) for (int j = 1; j < clos.Count; j++) engine.InsertColumnWithFormat("DATA_CĐR", cTB + j - 1, cTB);
            for (int i = 1; i < n; i++) engine.InsertRowWithFormat("DATA_CĐR", rSV + i - 1, rSV);

            var cols10 = LayCols(ws, rSV, "{{CLO_Diem10}}");
            var colsTB = cTB > 0 ? LayCols(ws, rSV, "{{TB_CLO_Diem}}") : new List<int>();
            Gan(ws, rSV - 5, cols10[0], "{{BAI_Ten}}", "Điểm quá trình");
            Gan(ws, rSV - 4, cols10[0], "{{CLO_STT}}", "");
            for (int j = 0; j < clos.Count && j < cols10.Count; j++)
            {
                int col = cols10[j]; var cl = clos[j];
                Gan(ws, rSV - 3, col, "{{CLO_PLO}}", cl.PLO);
                Gan(ws, rSV - 2, col, "{{CLO_Ma}}", cl.Ma);
                Gan(ws, rSV - 1, col, "{{CLO_TrongSo}}", "");
            }
            if (colsTB.Count > 0)
            {
                Gan(ws, rSV - 5, colsTB[0], "{{TB_BAI_Ten}}", "Điểm quá trình");
                Gan(ws, rSV - 4, colsTB[0], "{{TB_CLO_STT}}", "");
                for (int j = 0; j < clos.Count && j < colsTB.Count; j++)
                {
                    int col = colsTB[j]; var cl = clos[j];
                    Gan(ws, rSV - 3, col, "{{TB_CLO_PLO}}", cl.PLO);
                    Gan(ws, rSV - 2, col, "{{TB_CLO_Ma}}", cl.Ma);
                    Gan(ws, rSV - 1, col, "{{TB_CLO_TrongSo}}", "");
                }
            }
            var rowsSV = LayRows(ws, "{{SV_MaSV}}");
            var wsB0 = engine.GetWorksheet("03B_CĐR"); string bName = wsB0 != null ? wsB0.Name : "03B_CĐR";
            for (int i = 0; i < rowsSV.Count && i < n; i++)
            {
                int row = rowsSV[i]; var sv = dsSV[i];
                Gan(ws, row, LayCols(ws, row, "{{SV_STT}}").FirstOrDefault(), "{{SV_STT}}", i + 1);
                Gan(ws, row, LayCols(ws, row, "{{SV_MaSV}}").FirstOrDefault(), "{{SV_MaSV}}", sv.MaSV);
                var ht = TachHoTen(sv.HoTen);
                Gan(ws, row, LayCols(ws, row, "{{SV_Ho}}").FirstOrDefault(), "{{SV_Ho}}", ht.ho);
                Gan(ws, row, LayCols(ws, row, "{{SV_Ten}}").FirstOrDefault(), "{{SV_Ten}}", ht.ten);
                Gan(ws, row, LayCols(ws, row, "{{SV_Lop}}").FirstOrDefault(), "{{SV_Lop}}", lop.MaLopHP);

                // Ô CLO LINK TỪ 03B (tự động nhảy khi 03B thay đổi)
                for (int j = 0; j < clos.Count; j++)
                {
                    var f = Ref03B(j, i, bName);
                    if (f == null) continue;
                    if (j < cols10.Count) ws.Cells[row, cols10[j]].Formula = f;
                    if (j < colsTB.Count) ws.Cells[row, colsTB[j]].Formula = f;
                }
            }
        }

        // Sheet điểm PLO: (1) trong học phần này = trung bình các CLO gắn với PLO (cùng cách tính với v_PLO_DongGop_SinhVien);
        // (2) cấp CTĐT theo QĐ 5396 = gộp theo tín chỉ với các học phần cốt lõi đã công bố (số liệu lấy từ CSDL, ghi ở sheet ẩn _PLO_DATA)
        // và học phần này (tính trực tiếp bằng công thức, nên đổi điểm là tự tính lại). Ngưỡng đạt ở ô D3.
        private void ThemSheetPLO(ExcelTokenEngine engine, List<CloInfo> clos, List<SinhVienLopDTO> dsSV, int lopHocPhanId)
        {
            int n = dsSV.Count;
            if (n <= 0 || _inFirst <= 0 || _inCols.Count == 0) return;
            var nhomPLO = new List<KeyValuePair<string, List<int>>>();
            for (int j = 0; j < clos.Count && j < _inCols.Count; j++)
                foreach (var p in (clos[j].PLO ?? "").Split(new[] { ',', ';' }, StringSplitOptions.RemoveEmptyEntries).Select(x => x.Trim()).Where(x => x.Length > 0))
                {
                    var g = nhomPLO.FirstOrDefault(k => k.Key == p);
                    if (g.Value == null) nhomPLO.Add(g = new KeyValuePair<string, List<int>>(p, new List<int>()));
                    g.Value.Add(j);
                }
            if (nhomPLO.Count == 0) return;
            nhomPLO = nhomPLO.OrderBy(k => k.Key, StringComparer.OrdinalIgnoreCase).ToList();

            var cu = engine.Workbook.Worksheets["06_PLO"]; if (cu != null) engine.Workbook.Worksheets.Delete(cu);
            var ws = engine.Workbook.Worksheets.Add("06_PLO");
            string src = "'" + _inSheet + "'!";
            int k0 = 5, kq = k0 + nhomPLO.Count, hdr = 6, first = 7, last = first + n - 1;

            ws.Cells[1, 1].Value = "ĐIỂM CHUẨN ĐẦU RA CHƯƠNG TRÌNH (PLO) CỦA HỌC PHẦN";
            ws.Cells[1, 1].Style.Font.Bold = true; ws.Cells[1, 1].Style.Font.Size = 14;
            ws.Cells[2, 1].Value = "Học phần:"; ws.Cells[2, 3].Formula = "='03B_CĐR'!C8";
            // Ngưỡng đạt PLO cố định 4,0 theo QĐ 5396 (khớp CSDL v_DiemPLO_SinhVien), không cho sửa trong file
            ws.Cells[3, 1].Value = "Ngưỡng đạt PLO (thang 10):"; ws.Cells[3, 4].Value = "4,0";
            ws.Cells[3, 4].Style.Font.Bold = true; ws.Cells[3, 4].Style.HorizontalAlignment = ExcelHorizontalAlignment.Right;
            ws.Cells[3, 5].Value = "(cố định theo QĐ 5396/QĐ-DCT: đạt từ 4,0 trở lên)";
            ws.Cells[4, 1].Value = "Điểm PLO = trung bình điểm các CLO gắn với PLO đó trong học phần này (sheet " + _inSheet + ").";
            ws.Cells[4, 1].Style.Font.Italic = true;
            string thr = "4";

            string[] tieuDe = { "STT", "Mã SV", "Họ và tên", "Lớp" };
            for (int c = 0; c < tieuDe.Length; c++) ws.Cells[hdr, c + 1].Value = tieuDe[c];
            for (int g = 0; g < nhomPLO.Count; g++)
            {
                ws.Cells[hdr - 1, k0 + g].Value = string.Join(", ", nhomPLO[g].Value.Select(j => clos[j].Ma));
                ws.Cells[hdr, k0 + g].Value = nhomPLO[g].Key;
            }
            ws.Cells[hdr - 1, 4].Value = "CLO liên quan:";
            ws.Cells[hdr, kq].Value = "Kết quả PLO";

            for (int i = 0; i < n; i++)
            {
                int r = first + i, ri = _inFirst + i;
                ws.Cells[r, 1].Value = i + 1;
                ws.Cells[r, 2].Formula = "=" + src + "B" + ri;
                ws.Cells[r, 3].Formula = "=" + src + "C" + ri + "&\" \"&" + src + "D" + ri;
                ws.Cells[r, 4].Formula = "=" + src + "E" + ri;
                for (int g = 0; g < nhomPLO.Count; g++)
                {
                    var refs = string.Join(",", nhomPLO[g].Value.Select(j => src + ColLetter(_inCols[j]) + ri));
                    ws.Cells[r, k0 + g].Formula = "=IFERROR(ROUND(AVERAGE(" + refs + "),2),\"\")";
                    ws.Cells[r, k0 + g].Style.Numberformat.Format = "0.00";
                }
                string rng = ColLetter(k0) + r + ":" + ColLetter(kq - 1) + r;
                ws.Cells[r, kq].Formula = "=IF(COUNT(" + rng + ")=0,\"\",IF(COUNTIF(" + rng + ",\"<\"&" + thr + ")=0,\"ĐẠT\",\"KHÔNG ĐẠT\"))";
            }

            string[] nhan = { "SV có điểm", "SV đạt", "Tỷ lệ đạt", "Điểm TB" };
            for (int t = 0; t < nhan.Length; t++) ws.Cells[last + 2 + t, 3].Value = nhan[t];
            for (int g = 0; g < nhomPLO.Count; g++)
            {
                string L = ColLetter(k0 + g), rng = L + first + ":" + L + last;
                ws.Cells[last + 2, k0 + g].Formula = "=COUNT(" + rng + ")";
                ws.Cells[last + 3, k0 + g].Formula = "=COUNTIF(" + rng + ",\">=\"&" + thr + ")";
                ws.Cells[last + 4, k0 + g].Formula = "=IF(" + L + (last + 2) + "=0,0," + L + (last + 3) + "/" + L + (last + 2) + ")";
                ws.Cells[last + 4, k0 + g].Style.Numberformat.Format = "0.0%";
                ws.Cells[last + 5, k0 + g].Formula = "=IFERROR(ROUND(AVERAGE(" + rng + "),2),\"\")";
                ws.Cells[last + 5, k0 + g].Style.Numberformat.Format = "0.00";
            }

            var head = ws.Cells[hdr, 1, hdr, kq];
            head.Style.Font.Bold = true; head.Style.Font.Color.SetColor(System.Drawing.Color.White);
            head.Style.Fill.PatternType = ExcelFillStyle.Solid;
            head.Style.Fill.BackgroundColor.SetColor(System.Drawing.Color.FromArgb(52, 73, 94));
            head.Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
            var body = ws.Cells[hdr, 1, last, kq];
            body.Style.Border.Top.Style = body.Style.Border.Bottom.Style =
                body.Style.Border.Left.Style = body.Style.Border.Right.Style = ExcelBorderStyle.Thin;
            ws.Cells[hdr - 1, 4, hdr - 1, kq].Style.Font.Italic = true;
            ws.Cells[first, k0, last, kq].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
            ws.Cells[last + 2, 3, last + 5, kq].Style.Font.Bold = true;
            ws.Cells[last + 2, k0, last + 5, kq].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;

            // tô đỏ ô PLO dưới ngưỡng và chữ KHÔNG ĐẠT
            var cf1 = ws.ConditionalFormatting.AddExpression(ws.Cells[first, k0, last, kq - 1]);
            cf1.Formula = "AND(ISNUMBER(" + ColLetter(k0) + first + ")," + ColLetter(k0) + first + "<" + thr + ")";
            cf1.Style.Font.Color.Color = System.Drawing.Color.FromArgb(198, 40, 40);
            cf1.Style.Fill.PatternType = ExcelFillStyle.Solid; cf1.Style.Fill.BackgroundColor.Color = System.Drawing.Color.FromArgb(255, 235, 238);
            var cf2 = ws.ConditionalFormatting.AddExpression(ws.Cells[first, kq, last, kq]);
            cf2.Formula = ColLetter(kq) + first + "=\"KHÔNG ĐẠT\"";
            cf2.Style.Font.Color.Color = System.Drawing.Color.FromArgb(198, 40, 40);

            ws.Column(1).Width = 6; ws.Column(2).Width = 14; ws.Column(3).Width = 28; ws.Column(4).Width = 14;
            for (int c = k0; c <= kq; c++) ws.Column(c).Width = 14;
            ws.View.FreezePanes(first, 5);

            // ===== PLO cấp CTĐT =====
            var hp = DbHelper.Sql(
                @"SELECT hp.HocPhanId, hp.CTDTId, hp.SoTinChi, hp.LaHocPhanCotLoi FROM LopHocPhan l
                  JOIN HocPhan hp ON hp.HocPhanId = l.HocPhanId WHERE l.LopHocPhanId = @l",
                new System.Data.SqlClient.SqlParameter("@l", lopHocPhanId));
            if (hp.Rows.Count == 0) return;
            int hpId = Convert.ToInt32(hp.Rows[0]["HocPhanId"]);
            int tc = Convert.ToInt32(hp.Rows[0]["SoTinChi"]);
            int coi = hp.Rows[0]["LaHocPhanCotLoi"] != DBNull.Value && Convert.ToBoolean(hp.Rows[0]["LaHocPhanCotLoi"]) ? 1 : 0;
            var dsPLO = DbHelper.Sql("SELECT MaPLO FROM PLO WHERE CTDTId = @c ORDER BY ThuTu, MaPLO",
                new System.Data.SqlClient.SqlParameter("@c", Convert.ToInt32(hp.Rows[0]["CTDTId"])))
                .Rows.Cast<System.Data.DataRow>().Select(r => Convert.ToString(r["MaPLO"])).ToList();
            if (dsPLO.Count == 0) return;

            var khac = new Dictionary<string, decimal[]>();
            foreach (System.Data.DataRow r in DbHelper.Sql(
                @"SELECT sv.MaSV, p.MaPLO, SUM(g.DiemCLO_TB * g.SoTinChi) AS S, SUM(g.SoTinChi) AS T
                  FROM dbo.v_PLO_DongGop_SinhVien g
                  JOIN SinhVien sv ON sv.SinhVienId = g.SinhVienId JOIN PLO p ON p.PLOId = g.PLOId
                  WHERE g.HocPhanId <> @hp AND g.SinhVienId IN (SELECT SinhVienId FROM DangKyHocPhan WHERE LopHocPhanId = @l)
                  GROUP BY sv.MaSV, p.MaPLO",
                new System.Data.SqlClient.SqlParameter("@hp", hpId), new System.Data.SqlClient.SqlParameter("@l", lopHocPhanId)).Rows)
                khac[Convert.ToString(r["MaSV"]) + "|" + Convert.ToString(r["MaPLO"])] = new[] { Convert.ToDecimal(r["S"]), Convert.ToDecimal(r["T"]) };

            var cuD = engine.Workbook.Worksheets["_PLO_DATA"]; if (cuD != null) engine.Workbook.Worksheets.Delete(cuD);
            var wd = engine.Workbook.Worksheets.Add("_PLO_DATA");
            wd.Cells[1, 1].Value = "MaSV";
            for (int m = 0; m < dsPLO.Count; m++) { wd.Cells[1, 2 + 2 * m].Value = dsPLO[m] + "_Tong(diem*TC)"; wd.Cells[1, 3 + 2 * m].Value = dsPLO[m] + "_TongTC"; }
            for (int i = 0; i < n; i++)
            {
                wd.Cells[i + 2, 1].Value = dsSV[i].MaSV;
                for (int m = 0; m < dsPLO.Count; m++)
                {
                    decimal[] v;
                    khac.TryGetValue(dsSV[i].MaSV + "|" + dsPLO[m], out v);
                    wd.Cells[i + 2, 2 + 2 * m].Value = v == null ? 0m : v[0];
                    wd.Cells[i + 2, 3 + 2 * m].Value = v == null ? 0m : v[1];
                }
            }
            engine.HideSheet("_PLO_DATA", false);

            // bảng PLO cấp CTĐT đặt dưới bảng PLO học phần (cùng cột A-D), không đặt ngang bên phải
            int hdr2 = last + 9, first2 = hdr2 + 1, last2 = hdr2 + n;
            int c0 = 5, kq2 = c0 + dsPLO.Count;
            ws.Cells[2, 5].Value = "Số tín chỉ:"; ws.Cells[2, 6].Value = tc;
            ws.Cells[2, 7].Value = "Cốt lõi (1/0):"; ws.Cells[2, 8].Value = coi;
            ws.Cells[2, 6].Style.Fill.PatternType = ExcelFillStyle.Solid; ws.Cells[2, 8].Style.Fill.PatternType = ExcelFillStyle.Solid;
            ws.Cells[2, 6].Style.Fill.BackgroundColor.SetColor(System.Drawing.Color.FromArgb(255, 242, 204));
            ws.Cells[2, 8].Style.Fill.BackgroundColor.SetColor(System.Drawing.Color.FromArgb(255, 242, 204));
            ws.Cells[hdr2 - 2, 1].Value = "PLO CẤP CTĐT (QĐ 5396: gộp theo tín chỉ các học phần cốt lõi đã công bố điểm + học phần này)";
            ws.Cells[hdr2 - 2, 1].Style.Font.Bold = true;
            ws.Cells[hdr2 - 1, 1].Value = coi == 1
                ? "Học phần này là học phần cốt lõi nên được tính vào PLO cấp CTĐT."
                : "Học phần này không phải học phần cốt lõi (ô H2 = 0) nên chưa được tính; PLO chỉ có số khi sinh viên đã có học phần cốt lõi khác được công bố điểm. Đổi H2 = 1 để xem điểm khi tính cả học phần này.";
            ws.Cells[hdr2 - 1, 1].Style.Font.Italic = true;
            ws.Cells[hdr2, 1].Value = "STT"; ws.Cells[hdr2, 2].Value = "Mã SV"; ws.Cells[hdr2, 3].Value = "Họ và tên"; ws.Cells[hdr2, 4].Value = "Lớp";
            for (int m = 0; m < dsPLO.Count; m++) ws.Cells[hdr2, c0 + m].Value = dsPLO[m];
            ws.Cells[hdr2, kq2].Value = "Kết quả PLO CTĐT";

            for (int i = 0; i < n; i++)
            {
                int r = first2 + i, rUp = first + i;
                ws.Cells[r, 1].Value = i + 1;
                ws.Cells[r, 2].Formula = "=B" + rUp; ws.Cells[r, 3].Formula = "=C" + rUp; ws.Cells[r, 4].Formula = "=D" + rUp;
                for (int m = 0; m < dsPLO.Count; m++)
                {
                    string sK = "'_PLO_DATA'!" + ColLetter(2 + 2 * m) + (i + 2), tK = "'_PLO_DATA'!" + ColLetter(3 + 2 * m) + (i + 2);
                    int g = nhomPLO.FindIndex(k => k.Key == dsPLO[m]);
                    string x = g < 0 ? null : ColLetter(k0 + g) + rUp;
                    string them = x == null ? "0" : "IF(ISNUMBER(" + x + ")," + x + "*$F$2*$H$2,0)";
                    string themTC = x == null ? "0" : "IF(ISNUMBER(" + x + "),$F$2*$H$2,0)";
                    ws.Cells[r, c0 + m].Formula = "=IFERROR(ROUND((" + sK + "+" + them + ")/(" + tK + "+" + themTC + "),2),\"\")";
                    ws.Cells[r, c0 + m].Style.Numberformat.Format = "0.00";
                }
                string rg = ColLetter(c0) + r + ":" + ColLetter(kq2 - 1) + r;
                ws.Cells[r, kq2].Formula = "=IF(COUNT(" + rg + ")=0,\"\",IF(COUNTIF(" + rg + ",\"<\"&" + thr + ")=0,\"ĐẠT\",\"KHÔNG ĐẠT\"))";
            }
            for (int t = 0; t < nhan.Length; t++) ws.Cells[last2 + 2 + t, 3].Value = nhan[t];
            for (int m = 0; m < dsPLO.Count; m++)
            {
                string L = ColLetter(c0 + m), rg = L + first2 + ":" + L + last2;
                ws.Cells[last2 + 2, c0 + m].Formula = "=COUNT(" + rg + ")";
                ws.Cells[last2 + 3, c0 + m].Formula = "=COUNTIF(" + rg + ",\">=\"&" + thr + ")";
                ws.Cells[last2 + 4, c0 + m].Formula = "=IF(" + L + (last2 + 2) + "=0,0," + L + (last2 + 3) + "/" + L + (last2 + 2) + ")";
                ws.Cells[last2 + 4, c0 + m].Style.Numberformat.Format = "0.0%";
                ws.Cells[last2 + 5, c0 + m].Formula = "=IFERROR(ROUND(AVERAGE(" + rg + "),2),\"\")";
                ws.Cells[last2 + 5, c0 + m].Style.Numberformat.Format = "0.00";
            }
            var head2 = ws.Cells[hdr2, 1, hdr2, kq2];
            head2.Style.Font.Bold = true; head2.Style.Font.Color.SetColor(System.Drawing.Color.White);
            head2.Style.Fill.PatternType = ExcelFillStyle.Solid;
            head2.Style.Fill.BackgroundColor.SetColor(System.Drawing.Color.FromArgb(21, 101, 192));
            head2.Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
            var body2 = ws.Cells[hdr2, 1, last2, kq2];
            body2.Style.Border.Top.Style = body2.Style.Border.Bottom.Style =
                body2.Style.Border.Left.Style = body2.Style.Border.Right.Style = ExcelBorderStyle.Thin;
            ws.Cells[first2, c0, last2, kq2].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
            ws.Cells[last2 + 2, 3, last2 + 5, kq2].Style.Font.Bold = true;
            ws.Cells[last2 + 2, c0, last2 + 5, kq2].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
            var cf3 = ws.ConditionalFormatting.AddExpression(ws.Cells[first2, c0, last2, kq2 - 1]);
            cf3.Formula = "AND(ISNUMBER(" + ColLetter(c0) + first2 + ")," + ColLetter(c0) + first2 + "<" + thr + ")";
            cf3.Style.Font.Color.Color = System.Drawing.Color.FromArgb(198, 40, 40);
            cf3.Style.Fill.PatternType = ExcelFillStyle.Solid; cf3.Style.Fill.BackgroundColor.Color = System.Drawing.Color.FromArgb(255, 235, 238);
            var cf4 = ws.ConditionalFormatting.AddExpression(ws.Cells[first2, kq2, last2, kq2]);
            cf4.Formula = ColLetter(kq2) + first2 + "=\"KHÔNG ĐẠT\"";
            cf4.Style.Font.Color.Color = System.Drawing.Color.FromArgb(198, 40, 40);
            for (int c = kq + 1; c <= kq2; c++) if (ws.Column(c).Width < 14) ws.Column(c).Width = 14;
            ws.Column(kq2).Width = Math.Max(ws.Column(kq2).Width, 18);
        }

        private void Dien5B(ExcelTokenEngine engine, string sh, List<CloInfo> clos,
            List<SinhVienLopDTO> dsSV, BangDiemLopDTO bang, GVLopHocPhanDTO lop,
            Dictionary<int, Dictionary<string, decimal?>> diemCLO, int n, bool thongKe, bool tongKet)
        {
            var ws = engine.GetWorksheet(sh); if (ws == null || clos.Count == 0) return;
            int rSV = TimDong(ws, "{{SV_MaSV}}"); if (rSV <= 0) return;
            int c0 = LayCols(ws, rSV, "{{CLO_DiemTB}}").FirstOrDefault(); if (c0 <= 0) return;
            for (int j = 1; j < clos.Count; j++) engine.InsertColumnWithFormat(sh, c0 + j - 1, c0);
            for (int i = 1; i < n; i++) engine.InsertRowWithFormat(sh, rSV + i - 1, rSV);

            var cols = LayCols(ws, rSV, "{{CLO_DiemTB}}");
            int cKQ = LayCols(ws, rSV, "{{SV_KetQuaCDR}}").FirstOrDefault();
            int cGPA = LayCols(ws, rSV, "{{SV_GPA}}").FirstOrDefault();
            for (int j = 0; j < clos.Count && j < cols.Count; j++)
            {
                int col = cols[j]; var cl = clos[j];
                Gan(ws, rSV - 3, col, "{{CLO_PLO}}", cl.PLO);
                Gan(ws, rSV - 2, col, "{{CLO_Ma}}", cl.Ma);
            }

            var wsB0 = engine.GetWorksheet("03B_CĐR"); string bName = wsB0 != null ? wsB0.Name : "03B_CĐR";
            var rowsSV = LayRows(ws, "{{SV_MaSV}}");
            for (int i = 0; i < rowsSV.Count && i < n; i++)
            {
                int row = rowsSV[i]; var sv = dsSV[i];
                Gan(ws, row, LayCols(ws, row, "{{SV_STT}}").FirstOrDefault(), "{{SV_STT}}", i + 1);
                Gan(ws, row, LayCols(ws, row, "{{SV_MaSV}}").FirstOrDefault(), "{{SV_MaSV}}", sv.MaSV);
                var ht = TachHoTen(sv.HoTen);
                Gan(ws, row, LayCols(ws, row, "{{SV_Ho}}").FirstOrDefault(), "{{SV_Ho}}", ht.ho);
                Gan(ws, row, LayCols(ws, row, "{{SV_Ten}}").FirstOrDefault(), "{{SV_Ten}}", ht.ten);
                Gan(ws, row, LayCols(ws, row, "{{SV_Lop}}").FirstOrDefault(), "{{SV_Lop}}", lop.MaLopHP);

                // CLO LINK TỪ 03B
                for (int j = 0; j < clos.Count && j < cols.Count; j++)
                {
                    var f = Ref03B(j, i, bName);
                    if (f != null) ws.Cells[row, cols[j]].Formula = f;
                }
                // KẾT QUẢ CDR: CÔNG THỨC IF TỰ ĐỘNG
                if (cKQ > 0 && cols.Count > 0)
                {
                    int rDD = TimDong(ws, "{{CLO_DiemDat}}");
                    if (rDD > 0)
                    {
                        var conds = cols.Take(clos.Count).Select(c => ColLetter(c) + row + ">=" + ColLetter(c) + "$" + rDD);
                        ws.Cells[row, cKQ].Formula = "=IF(AND(" + string.Join(",", conds) + "),\"ĐẠT\",\"KHÔNG ĐẠT\")";
                    }
                    else
                    {
                        // Fallback: tính tĩnh
                        var sc = bang.DS?.Find(x => x.SinhVienId == sv.SinhVienId);
                        bool dat = true;
                        if (diemCLO.TryGetValue(sv.SinhVienId, out var mm))
                            for (int j = 0; j < clos.Count; j++)
                            {
                                decimal ng = clos[j].Nguong / 10m;
                                if (!mm.TryGetValue(clos[j].Ma, out var d) || d == null || d.Value < ng) { dat = false; break; }
                            }
                        else dat = false;
                        ws.Cells[row, cKQ].Value = dat ? "ĐẠT" : "KHÔNG ĐẠT";
                    }
                }
                // GPA LINK TỪ 03A
                if (cGPA > 0 && _aGpaCol > 0 && _aFirst > 0)
                    ws.Cells[row, cGPA].Formula = "='" + _aSheet + "'!" + ColLetter(_aGpaCol) + (_aFirst + i);
                else if (cGPA > 0)
                {
                    var sc = bang.DS?.Find(x => x.SinhVienId == sv.SinhVienId);
                    var g = TinhGPA(sc, bang.CauTruc); if (g != null) ws.Cells[row, cGPA].Value = g.Value;
                }
            }

            if (thongKe)
            {
                int rMax = TimDong(ws, "{{CLO_Max}}"), rNg = TimDong(ws, "{{CLO_Nguong}}"),
                    rDD = TimDong(ws, "{{CLO_DiemDat}}"), rSD = TimDong(ws, "{{CLO_SVDat}}"),
                    rTL = TimDong(ws, "{{CLO_TyLe}}"), rKL = TimDong(ws, "{{CLO_KetLuan}}");
                for (int j = 0; j < clos.Count && j < cols.Count; j++)
                {
                    int col = cols[j];
                    int r0 = rowsSV[0], r1 = rowsSV[rowsSV.Count - 1];
                    string rng = ColLetter(col) + r0 + ":" + ColLetter(col) + r1;

                    if (rMax > 0) ws.Cells[rMax, col].Value = 10.0;
                    if (rNg > 0) { ws.Cells[rNg, col].Value = (double)(clos[j].Nguong / 100m); ws.Cells[rNg, col].Style.Numberformat.Format = "0%"; }
                    if (rDD > 0) ws.Cells[rDD, col].Formula = "=" + ColLetter(col) + "$" + rNg + "*10";
                    if (rSD > 0) ws.Cells[rSD, col].Formula = "=COUNTIF(" + rng + ",\">=\"&" + ColLetter(col) + "$" + rDD + ")";
                    if (rTL > 0) { ws.Cells[rTL, col].Formula = "=IF(COUNTA(" + rng + ")=0,0," + ColLetter(col) + rSD + "/COUNTA(" + rng + "))"; ws.Cells[rTL, col].Style.Numberformat.Format = "0.0%"; }
                    if (rKL > 0) ws.Cells[rKL, col].Formula = "=IF(" + ColLetter(col) + rTL + ">=0.5,\"ĐẠT\",\"KHÔNG ĐẠT\")";
                }
            }
            if (tongKet)
            {
                if (rowsSV.Count > 0) { _inSheet = ws.Name; _inFirst = rowsSV[0]; _inCols = cols; }
                int r0 = rowsSV.Count > 0 ? rowsSV[0] : 1;
                int r1 = rowsSV.Count > 0 ? rowsSV[rowsSV.Count - 1] : 1;
                int rT = TimDong(ws, "{{TongSV}}");
                int rG = TimDong(ws, "{{SoSVGPA}}");
                int rC = TimDong(ws, "{{SoSVCDR}}");
                int rDD = TimDong(ws, "{{CLO_DiemDat}}");

                if (rT > 0 && cols.Count > 0)
                    ws.Cells[rT, cols[0]].Formula = "=COUNTA(" + ColLetter(cols[0]) + r0 + ":" + ColLetter(cols[0]) + r1 + ")";
                if (rG > 0 && cols.Count > 0 && _aGpaCol > 0)
                    ws.Cells[rG, cols[0]].Formula = "=COUNTIF('" + _aSheet + "'!" + ColLetter(_aGpaCol) + _aFirst + ":" + ColLetter(_aGpaCol) + (_aFirst + n - 1) + ",\">=5\")";
                if (rC > 0 && cols.Count > 0 && rDD > 0)
                {
                    var conds = cols.Take(clos.Count).Select(c =>
                        "(" + ColLetter(c) + r0 + ":" + ColLetter(c) + r1 + ">=" + ColLetter(c) + "$" + rDD + ")");
                    ws.Cells[rC, cols[0]].Formula = "=SUMPRODUCT(" + string.Join("*", conds) + ")";
                }
            }
        }

        private void TaoMap(ExcelTokenEngine engine, List<CauTrucDiemDTO> baiKT)
        {
            var cu = engine.Workbook.Worksheets[SH_MAP]; if (cu != null) engine.Workbook.Worksheets.Delete(cu);
            var wsM = engine.Workbook.Worksheets.Add(SH_MAP);
            wsM.Cells[1, 1].Value = "BaiKiemTraId"; wsM.Cells[1, 2].Value = "TieuChiId";
            wsM.Cells[1, 3].Value = "Sheet"; wsM.Cells[1, 4].Value = "Col";
            int rm = 2;
            for (int bIdx = 0; bIdx < baiKT.Count; bIdx++)
            {
                string sh = "03B_CĐR KTL" + (bIdx + 1);
                var ws = engine.GetWorksheet(sh); if (ws == null) continue;
                int rSV = TimDong(ws, "{{SV_MaSV}}");
                var cols = LayCols(ws, rSV, "{{TC_Diem}}");
                var bai = baiKT[bIdx];
                for (int j = 0; j < bai.TieuChi.Count && j < cols.Count; j++)
                { wsM.Cells[rm, 1].Value = bai.BaiKiemTraId; wsM.Cells[rm, 2].Value = bai.TieuChi[j].TieuChiId; wsM.Cells[rm, 3].Value = ws.Name; wsM.Cells[rm, 4].Value = cols[j]; rm++; }
            }
            wsM.Hidden = eWorkSheetHidden.VeryHidden;
        }

        private static string LayToken(string s)
        {
            s = (s ?? "").Trim();
            if (s.Length >= 5 && s.StartsWith("{{") && s.EndsWith("}}")) return s;
            return null;
        }

        private static int TimDong(ExcelWorksheet ws, string token)
        {
            if (ws?.Dimension == null) return -1;
            for (int r = 1; r <= ws.Dimension.End.Row; r++)
                for (int c = 1; c <= ws.Dimension.End.Column; c++)
                    if (LayToken(ws.Cells[r, c].Value?.ToString()) == token) return r;
            return -1;
        }
        private static List<int> LayRows(ExcelWorksheet ws, string token)
        {
            var res = new List<int>();
            if (ws?.Dimension == null) return res;
            for (int r = 1; r <= ws.Dimension.End.Row; r++)
                for (int c = 1; c <= ws.Dimension.End.Column; c++)
                    if (LayToken(ws.Cells[r, c].Value?.ToString()) == token) { res.Add(r); break; }
            return res;
        }
        private static List<int> LayCols(ExcelWorksheet ws, int row, string token)
        {
            var res = new List<int>();
            if (ws?.Dimension == null || row <= 0) return res;
            for (int c = 1; c <= ws.Dimension.End.Column; c++)
                if (LayToken(ws.Cells[row, c].Value?.ToString()) == token) res.Add(c);
            return res;
        }
        private static void Gan(ExcelWorksheet ws, int r, int c, string token, object val)
        {
            if (c <= 0 || r <= 0) return;
            if (LayToken(ws.Cells[r, c].Value?.ToString()) == token) ws.Cells[r, c].Value = val;
        }

        private static decimal? QuyDoi10(DiemSVDTO sc, CauTrucDiemDTO bai)
        {
            if (bai == null || sc?.ChiTiet == null) return null;
            decimal mx = 0, dat = 0; bool co = false;
            foreach (var t in bai.TieuChi) { mx += t.DiemToiDa; var d = sc.ChiTiet.Find(x => x.TieuChiId == t.TieuChiId); if (d != null && d.DiemDat != null) { dat += d.DiemDat.Value; co = true; } }
            return (co && mx > 0) ? Math.Round(dat / mx * 10m, 2) : (decimal?)null;
        }
        private static decimal? TinhGPA(DiemSVDTO sc, List<CauTrucDiemDTO> cauTruc)
        {
            if (sc == null) return null;
            if (sc.GPA?.DiemGPATongKet != null) return sc.GPA.DiemGPATongKet;
            decimal g = 0; bool co = false;
            foreach (var b in cauTruc) { var p = QuyDoi10(sc, b); if (p != null) { g += p.Value * (b.TrongSoHieuDung / 100m); co = true; } }
            return co ? Math.Round(g, 2) : (decimal?)null;
        }

        private static (string ho, string ten) TachHoTen(string hoTen)
        {
            hoTen = (hoTen ?? "").Trim(); int i = hoTen.LastIndexOf(' ');
            if (i < 0) return ("", hoTen); return (hoTen.Substring(0, i), hoTen.Substring(i + 1));
        }
        private static string ColName(int idx)
        {
            var s = ""; while (idx > 0) { int m = (idx - 1) % 26; s = (char)('A' + m) + s; idx = (idx - 1) / 26; }
            return s;
        }

        private static string Txt(decimal? v) => v == null ? "" : v.Value.ToString("0.##", CultureInfo.InvariantCulture);

        private static string ColLetter(int c)
        { string s = ""; while (c > 0) { int m = (c - 1) % 26; s = (char)('A' + m) + s; c = (c - 1) / 26; } return s; }

        private static void ThayTokenSheet(ExcelWorksheet ws, string token, string val)
        {
            if (ws?.Dimension == null) return;
            for (int r = 1; r <= ws.Dimension.End.Row; r++)
                for (int c = 1; c <= ws.Dimension.End.Column; c++)
                    if (ws.Cells[r, c].Value?.ToString()?.Trim() == token) ws.Cells[r, c].Value = val;
        }

        private static List<Tuple<int, int>> ViTriToken(ExcelWorksheet ws, string token)
        {
            var ds = new List<Tuple<int, int>>();
            if (ws?.Dimension == null) return ds;
            for (int r = 1; r <= ws.Dimension.End.Row; r++)
                for (int c = 1; c <= ws.Dimension.End.Column; c++)
                    if (ws.Cells[r, c].Value?.ToString()?.Trim() == token) ds.Add(Tuple.Create(r, c));
            return ds;
        }

        private static void MoRongVaThayToken(ExcelTokenEngine engine, ExcelWorksheet ws, string token, List<string> values)
        {
            var vt = ViTriToken(ws, token);
            if (vt.Count == 0 || values.Count == 0) return;
            for (int j = 0; j < values.Count - vt.Count; j++)
                engine.InsertColumnWithFormat(ws.Name, vt[0].Item2 + j, vt[0].Item2);
            vt = ViTriToken(ws, token);
            for (int i = 0; i < vt.Count && i < values.Count; i++)
                ws.Cells[vt[i].Item1, vt[i].Item2].Value = values[i];
        }

        private static void XoaColTokenSot(ExcelWorksheet ws, string token)
        {
            if (ws?.Dimension == null) return;
            for (int c = ws.Dimension.End.Column; c >= 1; c--)
            {
                bool con = false;
                for (int r = 1; r <= ws.Dimension.End.Row; r++)
                    if (ws.Cells[r, c].Value?.ToString()?.Trim() == token) { con = true; break; }
                if (con) ws.DeleteColumn(c);
            }
        }

        private static void AnColTrong(ExcelWorksheet ws)
        {
            if (ws?.Dimension == null) return;
            for (int c = ws.Dimension.End.Column; c >= 1; c--)
            {
                if (ws.Column(c).Hidden) continue;
                bool co = false;
                for (int r = 1; r <= ws.Dimension.End.Row; r++)
                {
                    var v = ws.Cells[r, c].Value;
                    if (v != null && v.ToString().Trim() != "") { co = true; break; }
                }
                if (!co) ws.Column(c).Hidden = true;
            }
        }

        private static void XoaDongThua(ExcelWorksheet ws, int lastRow)
        {
            if (ws?.Dimension == null || lastRow <= 0) return;
            int end = ws.Dimension.End.Row;
            if (end > lastRow) ws.DeleteRow(lastRow + 1, end - lastRow);
        }

        public JsonResult LayKetQuaCLO(int lopHocPhanId)
        {
            try
            {
                return Json(new { success = true, data = _svc.LayKetQuaCLO(lopHocPhanId, NguoiDungIdHienTai) },
                              JsonRequestBehavior.AllowGet);
            }
            catch (BusinessException ex) { return ThatBai(ex.Message); }
        }

        public JsonResult LayThongKeCLO(int lopHocPhanId)
        {
            try
            {
                return Json(new { success = true, data = _svc.LayThongKeCLO(lopHocPhanId, NguoiDungIdHienTai) },
                              JsonRequestBehavior.AllowGet);
            }
            catch (BusinessException ex) { return ThatBai(ex.Message); }
        }

        // =====================================================================
        // XEM CHI TIẾT LỚP (chỉ đọc) — danh sách SV + điểm + CLO
        // =====================================================================
        public ActionResult ChiTietLop(int lopHocPhanId)
        {
            try
            {
                ViewBag.Lop = _gvSvc.LayLopVaKiemTraQuyen(lopHocPhanId, NguoiDungIdHienTai);
                return View();
            }
            catch (BusinessException ex)
            {
                TempData["Loi"] = ex.Message;
                return RedirectToAction("Index", "GiangVien");
            }
        }

        public JsonResult LayChiTietLop(int lopHocPhanId)
        {
            try
            {
                var bang = _svc.LayBangDiem(lopHocPhanId, NguoiDungIdHienTai);
                return Json(new { success = true, data = bang }, JsonRequestBehavior.AllowGet);
            }
            catch (BusinessException ex) { return ThatBai(ex.Message); }
        }
    }
}