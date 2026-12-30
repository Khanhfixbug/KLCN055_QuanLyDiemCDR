using System;
using System.Collections.Generic;
using System.Web.Mvc;
using KLCN055_QuanLyDiemCDR.Areas.TBM.Data.DTOs;
using KLCN055_QuanLyDiemCDR.Areas.TBM.Services;
using Newtonsoft.Json;

namespace KLCN055_QuanLyDiemCDR.Areas.TBM.Controllers
{
    public class ImportLopHocPhanController : TBMBaseController
    {
        private readonly LopHocPhanImportService _svc = new LopHocPhanImportService();

        /* GET: /TBM/ImportLopHocPhan */
        public ActionResult Index()
        {
            // Chỉ các CTĐT được phân công cho bộ môn của TBM đang đăng nhập
            ViewBag.DsCTDT = _svc.LayDanhSachCTDT(NguoiDungId);
            return View();
        }

        /* GET: học kỳ thuộc 4 năm đào tạo của CTĐT được chọn (ô học kỳ tự lọc theo CTĐT) */
        [HttpGet]
        public ActionResult HocKyTheoCTDT(string maCTDT)
        {
            try
            {
                var ds = _svc.LayHocKyTheoCTDT(NguoiDungId, maCTDT);
                return Json(new { ok = true, items = ds }, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                return Json(new { ok = false, message = ex.Message }, JsonRequestBehavior.AllowGet);
            }
        }

        /* POST: xem trước danh sách thuộc bộ môn trong CTĐT đã chọn */
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Preview(string json, string maCTDT)
        {
            try
            {
                var rows = JsonConvert.DeserializeObject<List<LopHocPhanImportDto>>(
                    string.IsNullOrEmpty(json) ? "[]" : json);

                var kq = _svc.XemTruoc(NguoiDungId, maCTDT, rows);

                return JsonMax(new { ok = true, rows = kq.Rows, summary = kq.Summary });
            }
            catch (Exception ex)
            {
                return JsonMax(new { ok = false, message = ex.Message });
            }
        }

        /* POST: import chính thức */
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Import(string json, int hocKyId, string maCTDT)
        {
            try
            {
                var rows = JsonConvert.DeserializeObject<List<LopHocPhanImportDto>>(
                    string.IsNullOrEmpty(json) ? "[]" : json);

                var kq = _svc.Import(NguoiDungId, hocKyId, maCTDT, rows);

                return JsonMax(new { ok = true, summary = kq, details = kq.Details });
            }
            catch (Exception ex)
            {
                return JsonMax(new { ok = false, message = ex.Message });
            }
        }

        private JsonResult JsonMax(object data)
        {
            return new JsonResult
            {
                Data = data,
                JsonRequestBehavior = JsonRequestBehavior.DenyGet,
                MaxJsonLength = int.MaxValue
            };
        }
    }
}