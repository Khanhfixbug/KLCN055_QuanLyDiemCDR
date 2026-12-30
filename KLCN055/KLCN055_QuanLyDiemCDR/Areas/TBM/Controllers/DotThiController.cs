using System.Web.Mvc;
using KLCN055_QuanLyDiemCDR.Areas.CNHP.Data.Repositories;
using KLCN055_QuanLyDiemCDR.Areas.CNHP.Services;
using KLCN055_QuanLyDiemCDR.Helpers;
using KLCN055_QuanLyDiemCDR.Repositories;

namespace KLCN055_QuanLyDiemCDR.Areas.TBM.Controllers
{
    /// <summary>TBM duyệt / từ chối điểm thi tập trung do CNHP gửi lên.</summary>
    public class DotThiController : TBMBaseController
    {
        private readonly DotThiRepository _r = new DotThiRepository();

        public ActionResult Index()
        {
            try { ViewBag.HinhThuc = _r.DanhSachHinhThuc(NguoiDungId); }
            catch (BusinessException ex) { TempData["Loi"] = ex.Message; }
            return View(_r.DanhSach(NguoiDungId, 2));
        }

        public ActionResult ChiTiet(int id)
        {
            try { return View(_r.ChiTiet(id, NguoiDungId)); }
            catch (BusinessException ex) { TempData["Loi"] = ex.Message; return RedirectToAction("Index"); }
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Duyet(int id, string GhiChu)
        {
            try { _r.TBMDuyet(id, NguoiDungId, GhiChu); TempData["ThongBao"] = "TBM đã duyệt điểm thi tập trung, chuyển BCN Khoa công bố."; }
            catch (BusinessException ex) { TempData["Loi"] = ex.Message; }
            return RedirectToAction("ChiTiet", new { id });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult TuChoi(int id, string LyDo)
        {
            try { _r.TBMTuChoi(id, NguoiDungId, LyDo); TempData["ThongBao"] = "Đã từ chối, đợt thi trả về CNHP."; }
            catch (BusinessException ex) { TempData["Loi"] = ex.Message; }
            return RedirectToAction("ChiTiet", new { id });
        }

        public ActionResult XuatTongHop(int id)
        {
            try
            {
                var ct = _r.ChiTiet(id, NguoiDungId);
                return File(DotThiExcel.XuatTongHop(ct, _r.KetQuaTongHop(id, NguoiDungId)),
                    DotThiHelper.Excel, "TongHopDiemThi_" + ct.Tables[0].Rows[0]["MaHocPhan"] + ".xlsx");
            }
            catch (BusinessException ex) { TempData["Loi"] = ex.Message; return RedirectToAction("ChiTiet", new { id }); }
        }
    }
}
