using System;
using System.Web.Mvc;
using KLCN055_QuanLyDiemCDR.Areas.BCN.Data.Repositories;

namespace KLCN055_QuanLyDiemCDR.Areas.BCN.Controllers
{
    public class DiemController : BCNBaseController
    {
        private readonly BCNRepository _r = new BCNRepository();

        // GET: BCN/Diem/Index
        public ActionResult Index(int? lopHocPhanId, int? trangThai)
        {
            // Mặc định lọc "Chờ BCN công bố" (2); chọn "Tất cả" = -1
            int? loc = (trangThai.HasValue && trangThai.Value < 0) ? (int?)null : (trangThai ?? 3);
            ViewBag.TrangThaiLoc = loc;
            ViewBag.DsLop = _r.LayDanhSachLopChoCongBo(NguoiDungId, loc);
            ViewBag.LopChon = lopHocPhanId;

            if (lopHocPhanId.HasValue)
            {
                ViewBag.TrangThaiDiem = _r.LayTrangThaiDiem(lopHocPhanId.Value);
                ViewBag.DsDiem = _r.LayBangDiemChiTiet(lopHocPhanId.Value);
                ViewBag.DsLichSu = _r.LayLichSuDuyetDiem(lopHocPhanId.Value);
            }
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult CongBo(int LopHocPhanId, string GhiChu, int? trangThaiLoc)
        {
            try
            {
                _r.CongBoDiem(NguoiDungId, LopHocPhanId, GhiChu);
                TempData["ThongBao"] = "Đã CÔNG BỐ điểm chính thức cho lớp.";
            }
            catch (Exception ex) { TempData["Loi"] = ex.Message; }
            return RedirectToAction("Index", new { lopHocPhanId = LopHocPhanId, trangThai = trangThaiLoc });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult TuChoiCongBo(int LopHocPhanId, string LyDo, int? trangThaiLoc)
        {
            try
            {
                _r.TuChoiCongBoDiem(NguoiDungId, LopHocPhanId, LyDo);
                TempData["ThongBao"] = "Đã từ chối công bố – trả lớp về bước TBM ký.";
            }
            catch (Exception ex) { TempData["Loi"] = ex.Message; }
            return RedirectToAction("Index", new { lopHocPhanId = LopHocPhanId, trangThai = trangThaiLoc });
        }
    }
}