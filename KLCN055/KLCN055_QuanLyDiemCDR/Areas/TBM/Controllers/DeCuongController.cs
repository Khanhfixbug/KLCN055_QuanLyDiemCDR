using System;
using System.Linq;
using System.Web.Mvc;
using KLCN055_QuanLyDiemCDR.Areas.TBM.Data.Repositories;

namespace KLCN055_QuanLyDiemCDR.Areas.TBM.Controllers
{
    public class DeCuongController : TBMBaseController
    {
        private readonly DuyetRepository _r = new DuyetRepository();
        private readonly OBERepository _obe = new OBERepository();

        /* Chọn đề cương theo DeCuongId: mã học phần có thể trùng giữa các CTĐT */
        public ActionResult DuyetDeCuong(string trangThai, int? deCuongId)
        {
            ViewBag.TrangThaiLoc = trangThai ?? "";
            var ds = _r.LayDanhSachDeCuong(NguoiDungId, string.IsNullOrEmpty(trangThai) ? null : trangThai);
            ViewBag.DsDeCuong = ds;
            ViewBag.DeCuongIdChon = deCuongId;
            ViewBag.MaHocPhanChon = deCuongId.HasValue ? ds.Where(d => d.DeCuongId == deCuongId.Value).Select(d => d.MaHocPhan).FirstOrDefault() ?? "" : "";
            ViewBag.ChiTiet = null;
            if (deCuongId.HasValue)
            {
                try { ViewBag.ChiTiet = _r.LayChiTietDeCuong(NguoiDungId, deCuongId.Value); }
                catch (Exception ex) { TempData["Loi"] = ex.Message; }
            }
            return View();
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Duyet(int DeCuongId, string MaHocPhan, string GhiChu, string trangThaiLoc) { try { _r.DuyetDeCuong(NguoiDungId, DeCuongId, GhiChu); TempData["ThongBao"] = "Đã DUYỆT đề cương " + MaHocPhan + "."; } catch (Exception ex) { TempData["Loi"] = ex.Message; } return RedirectToAction("DuyetDeCuong", new { trangThai = trangThaiLoc, deCuongId = DeCuongId }); }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult TuChoi(int DeCuongId, string MaHocPhan, string LyDo, string trangThaiLoc) { try { _r.TuChoiDeCuong(NguoiDungId, DeCuongId, LyDo); TempData["ThongBao"] = "Đã từ chối đề cương " + MaHocPhan + "."; } catch (Exception ex) { TempData["Loi"] = ex.Message; } return RedirectToAction("DuyetDeCuong", new { trangThai = trangThaiLoc, deCuongId = DeCuongId }); }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult GuiLenBCN(int DeCuongId, string MaHocPhan, string GhiChu, string trangThaiLoc)
        {
            try
            {
                _r.GuiDeCuongLenBCN(NguoiDungId, DeCuongId, GhiChu);
                TempData["ThongBao"] = "Đã gửi đề cương " + MaHocPhan + " lên BCN Khoa duyệt lần cuối.";
            }
            catch (Exception ex) { TempData["Loi"] = ex.Message; }
            return RedirectToAction("DuyetDeCuong", new { trangThai = trangThaiLoc, deCuongId = DeCuongId });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult GuiVeCNHP(int DeCuongId, string MaHocPhan, string GhiChu, string trangThaiLoc)
        {
            try
            {
                _r.GuiVeCNHP(NguoiDungId, DeCuongId, GhiChu);
                TempData["ThongBao"] = "Đã trả đề cương " + MaHocPhan + " về CNHP (BCN từ chối).";
            }
            catch (Exception ex) { TempData["Loi"] = ex.Message; }
            return RedirectToAction("DuyetDeCuong", new { trangThai = trangThaiLoc, deCuongId = DeCuongId });
        }
    }
}