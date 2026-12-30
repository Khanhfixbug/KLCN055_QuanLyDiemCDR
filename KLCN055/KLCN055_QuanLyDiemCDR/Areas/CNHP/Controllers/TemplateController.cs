using System;
using System.Web.Mvc;
using KLCN055_QuanLyDiemCDR.Areas.CNHP.Data.DTOs;
using KLCN055_QuanLyDiemCDR.Areas.CNHP.Services;
using KLCN055_QuanLyDiemCDR.Repositories;

namespace KLCN055_QuanLyDiemCDR.Areas.CNHP.Controllers
{
    public class TemplateController : CNHPBaseController
    {
        private readonly ITemplateService _svc = new TemplateService();

        public ActionResult Index(int hocPhanId)
        {
            if (hocPhanId <= 0)
                return RedirectToAction("Index", "HocPhan", new { area = "CNHP" });
            return RedirectToAction("Index", "DeCuong", new { area = "CNHP", hocPhanId });
        }

        public JsonResult Lay(int hocPhanId)
        {
            try
            {
                _hpSvc.KiemTraQuyenCNHP(hocPhanId, NguoiDungIdHienTai);
                return Json(new { success = true, data = _svc.LayTemplate(hocPhanId) },
                            JsonRequestBehavior.AllowGet);
            }
            catch (BusinessException ex) { return ThatBai(ex.Message); }
            catch (Exception ex)         // ✅ MỚI: bọc lỗi bất ngờ
            {
                return ThatBai("Lỗi hệ thống khi tải template: " + ex.Message);
            }
        }

        [HttpPost]
        public JsonResult Luu(TemplateGocDTO dto)
        {
            try
            {
                if (dto == null || dto.HocPhanId <= 0)
                    return ThatBai("Dữ liệu template không hợp lệ.");
                _hpSvc.KiemTraQuyenCNHP(dto.HocPhanId, NguoiDungIdHienTai);
                _svc.LuuTemplate(dto);   // ← validate QT+CK=100% đã nằm trong Service
                return Json(new { success = true, message = "Đã lưu template gốc." });
            }
            catch (BusinessException ex) { return ThatBai(ex.Message); }
            catch (Exception ex)         // ✅ MỚI: bọc lỗi bất ngờ
            {
                return ThatBai("Lỗi hệ thống khi lưu template: " + ex.Message);
            }
        }
    }
}