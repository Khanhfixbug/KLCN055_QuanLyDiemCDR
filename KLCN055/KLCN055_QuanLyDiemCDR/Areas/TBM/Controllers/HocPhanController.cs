using System;
using System.Collections.Generic;
using System.Web.Mvc;
using KLCN055_QuanLyDiemCDR.Areas.TBM.Services;

namespace KLCN055_QuanLyDiemCDR.Areas.TBM.Controllers
{
    public class HocPhanController : TBMBaseController
    {
        private readonly HocPhanService _svc = new HocPhanService();
        private readonly CTDTService _ctdt = new CTDTService();

        public ActionResult TrangChu()
        {
            return View(_svc.LayCTDT_CoMonCuaBoMon(NguoiDungId));
        }

        public ActionResult DanhMuc(string maCTDT, int? boMonId, string tenMonHoc, bool chiCotLoi = false)
        {
            if (string.IsNullOrEmpty(maCTDT)) return RedirectToAction("TrangChu");
            ViewBag.DsCTDT = _ctdt.LayDanhSachCTDT();
            ViewBag.DsBoMon = _ctdt.LayDanhSachBoMon();
            ViewBag.MaCTDTLoc = maCTDT; ViewBag.BoMonIdLoc = boMonId;
            ViewBag.TenMonHocLoc = tenMonHoc ?? ""; ViewBag.ChiCotLoi = chiCotLoi;
            ViewBag.DsYeCau = _svc.LayYeCauCuaToi(NguoiDungId);
            return View(_svc.LayDanhSachFull(NguoiDungId, maCTDT, boMonId, string.IsNullOrEmpty(tenMonHoc) ? null : tenMonHoc, chiCotLoi));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult GuiYeCauSua(string MaHocPhan, string TenMonHoc, string MaTuQuan, string KhoiKienThuc,
            int? SoTinChi, int? SoTinChiLT, int? SoTinChiTH, string LoaiHP, bool LaHocPhanCotLoi, string MoTaYeCau,
            string maCTDTLoc, int? boMonIdLoc, string tenMonHocLoc, bool? chiCotLoiLoc)
        {
            try
            {
                string json = string.Format("{{\"TenMonHoc\":{0},\"MaTuQuan\":{1},\"KhoiKienThuc\":{2},\"SoTinChi\":{3},\"SoTinChiLyThuyet\":{4},\"SoTinChiThucHanh\":{5},\"LoaiHP\":{6},\"LaHocPhanCotLoi\":{7}}}",
                    JsonStr(TenMonHoc), JsonStr(MaTuQuan), JsonStr(KhoiKienThuc), SoTinChi.HasValue ? SoTinChi.Value.ToString() : "null",
                    SoTinChiLT.HasValue ? SoTinChiLT.Value.ToString() : "null", SoTinChiTH.HasValue ? SoTinChiTH.Value.ToString() : "null",
                    JsonStr(LoaiHP), LaHocPhanCotLoi ? "true" : "false");
                _svc.GuiYeCauSua(NguoiDungId, MaHocPhan, json, null, MoTaYeCau, maCTDTLoc);
                TempData["ThongBao"] = "Đã gửi yêu cầu sửa " + MaHocPhan + " lên BCN Khoa.";
            }
            catch (Exception ex) { TempData["Loi"] = ex.Message; }
            return RedirectToAction("DanhMuc", new { maCTDT = maCTDTLoc, boMonId = boMonIdLoc, tenMonHoc = tenMonHocLoc, chiCotLoi = chiCotLoiLoc.GetValueOrDefault() });
        }

        public ActionResult MaTranPLO(string maCTDT)
        {
            ViewBag.DsCTDT = _ctdt.LayDanhSachCTDT();
            if (string.IsNullOrEmpty(maCTDT)) { var ds = _ctdt.LayDanhSachCTDT(); if (ds.Count > 0) maCTDT = ds[0].MaCTDT; }
            ViewBag.MaCTDTLoc = maCTDT ?? "";
            return View(string.IsNullOrEmpty(maCTDT) ? new List<KLCN055_QuanLyDiemCDR.Areas.TBM.Data.DTOs.MaTranFullDto>() : _svc.LayMaTranFull(maCTDT));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult GuiYeCauMaTran(string MaHocPhan, string MoTaYeCau, string PLO1, string PLO2, string PLO3, string PLO4, string PLO5, string PLO6, string PLO7, string PLO8, string PLO9, string maCTDTLoc)
        {
            var parts = new List<string>();
            Action<string, string> add = (p, v) => { if (!string.IsNullOrWhiteSpace(v)) parts.Add(string.Format("{{\"MaPLO\":\"{0}\",\"KyHieu\":\"{1}\"}}", p, v)); };
            add("PLO1", PLO1); add("PLO2", PLO2); add("PLO3", PLO3); add("PLO4", PLO4); add("PLO5", PLO5);
            add("PLO6", PLO6); add("PLO7", PLO7); add("PLO8", PLO8); add("PLO9", PLO9);
            if (parts.Count == 0) TempData["Loi"] = "Chưa chọn giá trị PLO nào để đề xuất.";
            else
            {
                try { _svc.GuiYeCauSua(NguoiDungId, MaHocPhan, null, "[" + string.Join(",", parts) + "]", MoTaYeCau, maCTDTLoc); TempData["ThongBao"] = "Đã gửi yêu cầu sửa ma trận PLO môn " + MaHocPhan + "."; }
                catch (Exception ex) { TempData["Loi"] = ex.Message; }
            }
            return RedirectToAction("MaTranPLO", new { maCTDT = maCTDTLoc });
        }

        private static string JsonStr(string s) { return string.IsNullOrEmpty(s) ? "null" : "\"" + s.Replace("\\", "\\\\").Replace("\"", "\\\"") + "\""; }
    }
}