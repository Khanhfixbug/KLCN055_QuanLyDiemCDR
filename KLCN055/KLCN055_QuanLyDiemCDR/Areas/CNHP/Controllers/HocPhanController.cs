using System.Web.Mvc;
using KLCN055_QuanLyDiemCDR.Areas.CNHP.Data.DTOs;
using KLCN055_QuanLyDiemCDR.Areas.CNHP.Services;
using KLCN055_QuanLyDiemCDR.Repositories;

namespace KLCN055_QuanLyDiemCDR.Areas.CNHP.Controllers
{
    public class HocPhanController : CNHPBaseController
    {
        private readonly IHocPhanService _svc = new HocPhanService();
        private readonly ILopHocPhanService _lopSvc = new LopHocPhanService();

        public ActionResult Index(string tuKhoa)
        {
            ViewBag.TuKhoa = tuKhoa;
            bool laAdmin = VaiTroHienTai.Equals("Admin", System.StringComparison.OrdinalIgnoreCase);
            return View(_svc.LayDanhSach(tuKhoa, laAdmin ? (int?)null : NguoiDungIdHienTai));
        }

        public ActionResult Sua(int id)
        {
            try
            {
                _svc.KiemTraQuyenCNHP(id, NguoiDungIdHienTai);
                return View(_svc.LayTheoId(id));
            }
            catch (BusinessException ex) { TempData["Loi"] = ex.Message; return RedirectToAction("Index"); }
        }

        [HttpPost, ValidateAntiForgeryToken]
        public ActionResult Sua(HocPhanDTO dto)
        {
            if (!ModelState.IsValid) return View(dto);
            try
            {
                _svc.KiemTraQuyenCNHP(dto.HocPhanId, NguoiDungIdHienTai);
                _svc.CapNhat(dto);
                TempData["ThongBao"] = "Cập nhật học phần thành công.";
                return RedirectToAction("Index");
            }
            catch (BusinessException ex) { ModelState.AddModelError("", ex.Message); return View(dto); }
        }

        public JsonResult LopHocPhan(int hocPhanId, int? hocKyId = null)
        {
            try
            {
                _svc.KiemTraQuyenCNHP(hocPhanId, NguoiDungIdHienTai);
                return Json(new { success = true, data = _svc.LayLopHocPhan(hocPhanId, hocKyId) },
                            JsonRequestBehavior.AllowGet);
            }
            catch (BusinessException ex) { return ThatBai(ex.Message); }
        }

        /* ✅ THÊM chốt quyền lớp */
        public JsonResult ChiTietLop(int lopHocPhanId)
        {
            try
            {
                _lopSvc.KiemTraQuyenLop(lopHocPhanId, NguoiDungIdHienTai);
                return Json(new { success = true, data = _lopSvc.LayTheoId(lopHocPhanId) },
                            JsonRequestBehavior.AllowGet);
            }
            catch (BusinessException ex) { return ThatBai(ex.Message); }
        }

        [HttpPost]
        public JsonResult CloneTemplate(int lopHocPhanId)
        {
            try
            {
                _lopSvc.KiemTraQuyenLop(lopHocPhanId, NguoiDungIdHienTai);
                /* ✅ FIX CS7036: truyền đủ 2 tham số (service tự chốt quyền lần nữa bên trong) */
                _lopSvc.CloneTemplate(lopHocPhanId, NguoiDungIdHienTai);
                return Json(new { success = true, message = "Đã clone template gốc vào lớp." });
            }
            catch (BusinessException ex) { return ThatBai(ex.Message); }
        }

        [HttpPost]
        public JsonResult KhoaCauTruc(int lopHocPhanId)
        {
            try
            {
                _lopSvc.KhoaCauTruc(lopHocPhanId, NguoiDungIdHienTai);
                return Json(new { success = true, message = "Đã khóa cấu trúc điểm của lớp." });
            }
            catch (BusinessException ex) { return ThatBai(ex.Message); }
        }

        [HttpPost]
        public JsonResult GuiDuyet(int lopHocPhanId, string ghiChu = null)
        {
            try
            {
                _lopSvc.GuiCauTrucLenTBM(lopHocPhanId, NguoiDungIdHienTai, ghiChu);
                return Json(new { success = true, message = "Đã gửi cấu trúc lên TBM xem xét & ký duyệt." });
            }
            catch (BusinessException ex) { return ThatBai(ex.Message); }
        }

        [HttpPost]
        public JsonResult MoLaiChinhSua(int lopHocPhanId)
        {
            try
            {
                _lopSvc.MoLaiChinhSua(lopHocPhanId, NguoiDungIdHienTai);
                return Json(new { success = true, message = "Đã mở lại cấu trúc để chỉnh sửa theo ý kiến TBM." });
            }
            catch (BusinessException ex) { return ThatBai(ex.Message); }
        }

        public JsonResult LichSuDuyet(int lopHocPhanId)
        {
            try
            {
                _lopSvc.KiemTraQuyenLop(lopHocPhanId, NguoiDungIdHienTai);
                return Json(new { success = true, data = _lopSvc.LayLichSuDuyet(lopHocPhanId) },
                            JsonRequestBehavior.AllowGet);
            }
            catch (BusinessException ex) { return ThatBai(ex.Message); }
        }
    }
}