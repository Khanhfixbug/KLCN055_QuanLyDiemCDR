using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using KLCN055_QuanLyDiemCDR.Areas.BCN.Services;
using KLCN055_QuanLyDiemCDR.Areas.TBM.Data.DTOs;
using OfficeOpenXml;
using OfficeOpenXml.Style;

namespace KLCN055_QuanLyDiemCDR.Areas.BCN.Controllers
{
    public class CTDTController : BCNBaseController
    {
        private readonly BCNService _svc = new BCNService();

        /* ========== TRANG CHỦ: DANH SÁCH CTĐT CỦA KHOA + FORM TẠO ========== */
        public ActionResult Index()
        {
            ViewBag.DsKhoa = _svc.LayDanhSachKhoa();
            return View(_svc.LayCTDT_CuaKhoa(NguoiDungId));
        }

        /* ========== CHI TIẾT CTĐT: LƯỚI HP + 9 PLO TRÊN DÒNG + THÊM/XÓA/IMPORT ========== */
        public ActionResult ChiTiet(string maCTDT)
        {
            ViewBag.MaCTDT = maCTDT;
            ViewBag.DsBoMon = _svc.LayDanhSachBoMon();
            ViewBag.DsMaTran = _svc.LayMaTran(maCTDT);
            var ct = _svc.LayCTDT_CuaKhoa(NguoiDungId).FirstOrDefault(c => c.MaCTDT == maCTDT);
            ViewBag.DaKhoa = ct != null && ct.DaKhoa;
            return View(_svc.LayDanhSachHocPhan(NguoiDungId, maCTDT, null, null, false));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult KhoaCTDT(string MaCTDT, bool Khoa, string veTrang)
        {
            try
            {
                _svc.KhoaMoCTDT(NguoiDungId, MaCTDT, Khoa);
                TempData["ThongBao"] = Khoa ? "Đã khóa CTĐT " + MaCTDT + " — không ai thêm/sửa/xóa học phần trong đó được nữa."
                                             : "Đã mở khóa CTĐT " + MaCTDT + ".";
            }
            catch (Exception ex) { TempData["Loi"] = ex.Message; }
            return veTrang == "ChiTiet" ? RedirectToAction("ChiTiet", new { maCTDT = MaCTDT }) : RedirectToAction("Index");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult ThemCTDT(string MaCTDT, string TenCTDT, string KhoaApDung, int NamBanHanh, string MaKhoaQuanLy, int SoPLO = 9)
        {
            try
            {
                _svc.ThemCTDT(NguoiDungId, MaCTDT, TenCTDT, KhoaApDung, NamBanHanh, MaKhoaQuanLy, SoPLO);
                TempData["ThongBao"] = "Đã tạo CTĐT " + MaCTDT + ".";
            }
            catch (Exception ex) { TempData["Loi"] = ex.Message; }
            return RedirectToAction("Index");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult XoaCTDT(string MaCTDT)
        {
            try
            {
                _svc.XoaCTDT(NguoiDungId, MaCTDT);
                TempData["ThongBao"] = "Đã xóa CTĐT " + MaCTDT + ".";
            }
            catch (Exception ex) { TempData["Loi"] = ex.Message; }
            return RedirectToAction("Index");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult ThemHocPhan(string MaCTDT, string MaHocPhan, string MaTuQuan, string TenMonHoc,
            string KhoiKienThuc, int SoTinChi, int? SoTinChiLT, int? SoTinChiTH, string LoaiHP,
            bool LaHocPhanCotLoi, int? BoMonId, int ThuTu)
        {
            try
            {
                _svc.ThemHocPhan(NguoiDungId, MaCTDT, ThuTu, MaHocPhan, MaTuQuan, TenMonHoc,
                    KhoiKienThuc, SoTinChi, LoaiHP, LaHocPhanCotLoi, BoMonId, SoTinChiLT, SoTinChiTH);
                TempData["ThongBao"] = "Đã thêm học phần " + MaHocPhan + " vào " + MaCTDT + ".";
            }
            catch (Exception ex) { TempData["Loi"] = ex.Message; }
            return RedirectToAction("ChiTiet", new { maCTDT = MaCTDT });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult CapNhatHocPhan(string MaHocPhan, string TenMonHoc, string KhoiKienThuc,
            int? SoTinChi, int? SoTinChiLT, int? SoTinChiTH, string LoaiHP, bool LaHocPhanCotLoi,
            int? BoMonId, string MaCTDT)
        {
            try
            {
                _svc.SuaHocPhan(NguoiDungId, MaHocPhan, TenMonHoc, KhoiKienThuc,
                    SoTinChi, SoTinChiLT, SoTinChiTH, LoaiHP, LaHocPhanCotLoi, BoMonId, MaCTDT);
                TempData["ThongBao"] = "Đã cập nhật học phần " + MaHocPhan + ".";
            }
            catch (Exception ex) { TempData["Loi"] = ex.Message; }
            return RedirectToAction("ChiTiet", new { maCTDT = MaCTDT });
        }

        [HttpPost]
        public ActionResult XoaHocPhan(string MaHocPhan, string MaCTDT)
        {
            try
            {
                _svc.XoaHocPhan(NguoiDungId, MaHocPhan, MaCTDT);
                TempData["ThongBao"] = "Đã xóa học phần " + MaHocPhan + ".";
            }
            catch (Exception ex) { TempData["Loi"] = ex.Message; }
            return RedirectToAction("ChiTiet", new { maCTDT = MaCTDT });
        }

        [HttpPost]
        public JsonResult LuuCellPlo(string MaHocPhan, string MaPLO, string KyHieu, string MaCTDT)
        {
            try
            {
                _svc.LuuCellPLO(NguoiDungId, MaHocPhan, MaPLO, KyHieu, MaCTDT);
                try { _svc.SinhCLOTuMaTran(NguoiDungId, MaHocPhan, MaCTDT); } catch { }
                return Json(new { ok = true });
            }
            catch (Exception ex)
            {
                Response.StatusCode = 500;
                return Json(new { ok = false, message = ex.Message });
            }
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult PhanBoMon(string MaHocPhan, int? BoMonId, string maCTDT)
        {
            try
            {
                _svc.PhanBoMon(NguoiDungId, MaHocPhan, BoMonId, maCTDT);
                TempData["ThongBao"] = "Đã phân bộ môn cho " + MaHocPhan + ".";
            }
            catch (Exception ex) { TempData["Loi"] = ex.Message; }
            return RedirectToAction("ChiTiet", new { maCTDT = maCTDT });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult NhapExcel(string MaCTDT, HttpPostedFileBase FileExcel)
        {
            try
            {
                var kq = new ExcelImportService().ImportHocPhanTuExcel(FileExcel, MaCTDT, NguoiDungId);
                TempData["ThongBao"] = "Đã đọc " + kq.SoDongFile + " dòng, thêm mới " + kq.SoThemMoi + " học phần vào " + MaCTDT
                    + " (CTĐT hiện có " + kq.TongHocPhanCTDT + " học phần)."
                    + (kq.BoQua.Count > 0 ? " Bỏ qua " + kq.BoQua.Count + " dòng: " + string.Join("; ", kq.BoQua.GetRange(0, Math.Min(15, kq.BoQua.Count)))
                                            + (kq.BoQua.Count > 15 ? "; ..." : "") : "");
            }
            catch (Exception ex) { TempData["Loi"] = "Lỗi import Excel: " + ex.Message; }
            return RedirectToAction("ChiTiet", new { maCTDT = MaCTDT });
        }

        public ActionResult TaiMauExcel()
        {
            using (var package = new ExcelPackage())
            {
                var ws = package.Workbook.Worksheets.Add("MauImportHocPhan");
                ws.Cells[1, 1].Value = "STT"; ws.Cells[1, 2].Value = "Mã HP"; ws.Cells[1, 3].Value = "Mã tự quản";
                ws.Cells[1, 4].Value = "Tên môn học"; ws.Cells[1, 5].Value = "Khối kiến thức"; ws.Cells[1, 6].Value = "Số TC";
                ws.Cells[1, 7].Value = "Loại HP"; ws.Cells[1, 8].Value = "Cốt lõi (1/0)"; ws.Cells[1, 9].Value = "Mã Bộ môn";
                ws.Cells[1, 10].Value = "TC Lý thuyết"; ws.Cells[1, 11].Value = "TC Thực hành"; ws.Cells[1, 12].Value = "PLOs (JSON)";
                ws.Cells[2, 1].Value = 1; ws.Cells[2, 2].Value = "0101003472"; ws.Cells[2, 3].Value = "01200025";
                ws.Cells[2, 4].Value = "Nhập môn lập trình"; ws.Cells[2, 5].Value = "Cơ sở ngành"; ws.Cells[2, 6].Value = 3;
                ws.Cells[2, 7].Value = "Bắt buộc"; ws.Cells[2, 8].Value = 1; ws.Cells[2, 9].Value = "BM_KTPM";
                ws.Cells[2, 10].Value = 3; ws.Cells[2, 11].Value = 0;
                ws.Cells[2, 12].Value = "[{\"MaPLO\":\"PLO2\",\"KyHieu\":\"C3\"},{\"MaPLO\":\"PLO3\",\"KyHieu\":\"P3\"}]";
                using (var range = ws.Cells[1, 1, 1, 12])
                {
                    range.Style.Font.Bold = true;
                    range.Style.Fill.PatternType = ExcelFillStyle.Solid;
                    range.Style.Fill.BackgroundColor.SetColor(Color.LightGray);
                }
                ws.Cells.AutoFitColumns();
                var stream = new MemoryStream();
                package.SaveAs(stream);
                stream.Position = 0;
                return File(stream.ToArray(),
                    "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
                    "Mau_Import_HocPhan.xlsx");
            }
        }

        /* ========== MÀN CLO (tự sinh từ ma trận PLO) ========== */
        public ActionResult Clo(string maHocPhan, string maCTDT)
        {
            var dsHP = _svc.LayDanhSachHocPhan(NguoiDungId, maCTDT, null, null, false);
            ViewBag.DsHP = dsHP;
            ViewBag.MaCTDT = maCTDT;
            if (string.IsNullOrEmpty(maHocPhan) && dsHP.Count > 0) maHocPhan = dsHP[0].MaHocPhan;
            ViewBag.MaHocPhanChon = maHocPhan;
            return View(string.IsNullOrEmpty(maHocPhan)
                ? new List<CLOMaTranDto>()
                : _svc.LayCLO_CuaHocPhan(maHocPhan, maCTDT));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult SinhCLO(string MaHocPhan, string maCTDT)
        {
            try
            {
                _svc.SinhCLOTuMaTran(NguoiDungId, MaHocPhan, maCTDT);
                TempData["ThongBao"] = "Đã sinh lại danh sách CLO từ ma trận PLO cho " + MaHocPhan + ".";
            }
            catch (Exception ex) { TempData["Loi"] = ex.Message; }
            return RedirectToAction("Clo", new { maHocPhan = MaHocPhan, maCTDT = maCTDT });
        }


        [ChildActionOnly]
        public ActionResult CanhBao()
        {
            return PartialView("_CanhBao", new KLCN055_QuanLyDiemCDR.Areas.BCN.Data.Repositories.BCNRepository().LayCanhBaoDuyet(NguoiDungId));
        }
    }
}
