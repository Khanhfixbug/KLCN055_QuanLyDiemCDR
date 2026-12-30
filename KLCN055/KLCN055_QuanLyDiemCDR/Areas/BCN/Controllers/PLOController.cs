using System;
using System.Web.Mvc;
using KLCN055_QuanLyDiemCDR.Areas.BCN.Services;

namespace KLCN055_QuanLyDiemCDR.Areas.BCN.Controllers
{
    public class PLOController : BCNBaseController
    {
        private readonly BCNService _svc = new BCNService();

        public ActionResult Index(int? ctdtId)
        {
            ViewBag.DsCTDT = _svc.LayCTDT_CuaKhoa(NguoiDungId);
            ViewBag.CTDTChon = ctdtId;
            return View(_svc.LayDanhSachPLO(NguoiDungId, ctdtId));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Luu(int PLOId, string NoiDungPLO, string MucCN, string MucKS, int? ThuTu, int? ctdtLoc)
        {
            try
            {
                _svc.LuuPLO(NguoiDungId, PLOId, NoiDungPLO, MucCN, MucKS, ThuTu);
                TempData["ThongBao"] = "Cập nhật nội dung và mức năng lực PLO thành công.";
            }
            catch (Exception ex) { TempData["Loi"] = ex.Message; }
            return RedirectToAction("Index", new { ctdtId = ctdtLoc });
        }
    }
}
