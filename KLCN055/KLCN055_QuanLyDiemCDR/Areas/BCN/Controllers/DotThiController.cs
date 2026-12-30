using System.Web.Mvc;
using KLCN055_QuanLyDiemCDR.Areas.CNHP.Data.Repositories;
using KLCN055_QuanLyDiemCDR.Areas.CNHP.Services;
using KLCN055_QuanLyDiemCDR.Helpers;
using KLCN055_QuanLyDiemCDR.Repositories;

namespace KLCN055_QuanLyDiemCDR.Areas.BCN.Controllers
{
    /// <summary>BCN Khoa công bố điểm thi tập trung đã được TBM duyệt (công bố sẽ ghi điểm vào từng lớp).</summary>
    public class DotThiController : BCNBaseController
    {
        private readonly DotThiRepository _r = new DotThiRepository();

        public ActionResult Index()
        {
            try { ViewBag.HinhThuc = _r.DanhSachHinhThuc(NguoiDungId); }
            catch (BusinessException ex) { TempData["Loi"] = ex.Message; }
            return View(_r.DanhSach(NguoiDungId, 3));
        }

        public ActionResult ChiTiet(int id)
        {
            try { return View(_r.ChiTiet(id, NguoiDungId)); }
            catch (BusinessException ex) { TempData["Loi"] = ex.Message; return RedirectToAction("Index"); }
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult CongBo(int id, string GhiChu)
        {
            try { _r.BCNCongBo(id, NguoiDungId, GhiChu); TempData["ThongBao"] = "Đã công bố điểm thi tập trung và ghi điểm vào các lớp học phần."; }
            catch (BusinessException ex) { TempData["Loi"] = ex.Message; }
            return RedirectToAction("ChiTiet", new { id });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult TuChoi(int id, string LyDo)
        {
            try { _r.BCNTuChoi(id, NguoiDungId, LyDo); TempData["ThongBao"] = "Đã từ chối công bố, đợt thi trả về TBM."; }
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
