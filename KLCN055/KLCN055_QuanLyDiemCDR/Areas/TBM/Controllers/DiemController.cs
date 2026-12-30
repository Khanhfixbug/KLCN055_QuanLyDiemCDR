using System;
using System.Collections.Generic;
using System.Linq;
using System.Web.Mvc;
using KLCN055_QuanLyDiemCDR.Areas.TBM.Data.DTOs;
using KLCN055_QuanLyDiemCDR.Areas.TBM.Data.Repositories;

namespace KLCN055_QuanLyDiemCDR.Areas.TBM.Controllers
{
    public class DiemController : TBMBaseController
    {
        private readonly DuyetRepository _r = new DuyetRepository();
        private readonly DiemRepository _diem = new DiemRepository();

        public ActionResult KyDuyet(int? lopHocPhanId)
        {
            var dsLop = _r.LayDanhSachLop(NguoiDungId);
            ViewBag.DsLop = dsLop;
            ViewBag.LopChon = lopHocPhanId;

            // 👉 SỬA: Dùng TrangThaiDuyetDiem
            ViewBag.TrangThaiDiem = lopHocPhanId.HasValue
                ? dsLop.FirstOrDefault(x => x.LopHocPhanId == lopHocPhanId.Value)?.TrangThaiDuyetDiem
                : (int?)null;

            // 👇 THÊM MỚI: Load thông tin lớp + bảng điểm chi tiết để View hiển thị
            ViewBag.ThongTinLop = lopHocPhanId.HasValue
                ? dsLop.FirstOrDefault(x => x.LopHocPhanId == lopHocPhanId.Value)
                : null;

            if (lopHocPhanId.HasValue)
            {
                try
                {
                    ViewBag.DsDiem = _diem.LayBangDiemChiTiet(lopHocPhanId.Value);
                }
                catch (Exception ex)
                {
                    ViewBag.DsDiem = new List<DiemChiTietDto>();
                    TempData["Loi"] = "Không tải được bảng điểm chi tiết: " + ex.Message;
                }
            }
            else
            {
                ViewBag.DsDiem = new List<DiemChiTietDto>();
            }

            return View(lopHocPhanId.HasValue
                ? _r.LayLichSu(lopHocPhanId.Value)
                : new List<LichSuKyDuyetDto>());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult KyDuyetDiem(int LopHocPhanId, string GhiChu)
        {
            try
            {
                _r.KyDuyetDiem(NguoiDungId, LopHocPhanId, GhiChu);
                TempData["ThongBao"] = "Đã duyệt điểm (bước 3/4), lớp chuyển sang chờ BCN Khoa công bố.";
            }
            catch (Exception ex) { TempData["Loi"] = ex.Message; }
            return RedirectToAction("KyDuyet", new { lopHocPhanId = LopHocPhanId });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult TuChoiDiem(int LopHocPhanId, string LyDo)
        {
            try
            {
                _r.TuChoiDiem(NguoiDungId, LopHocPhanId, LyDo);
                TempData["Loi"] = "Đã trả lại lớp " + LopHocPhanId + " cho GV.";
            }
            catch (Exception ex) { TempData["Loi"] = ex.Message; }
            return RedirectToAction("KyDuyet", new { lopHocPhanId = LopHocPhanId });
        }
    }
}