using System;
using System.Linq;
using System.Web.Mvc;
using KLCN055_QuanLyDiemCDR.Areas.TBM.Data.Repositories;
using KLCN055_QuanLyDiemCDR.Areas.TBM.Services;

namespace KLCN055_QuanLyDiemCDR.Areas.TBM.Controllers
{
    public class OBEController : TBMBaseController
    {
        private readonly OBERepository _r = new OBERepository();
        private readonly CTDTService _ctdt = new CTDTService();
        private readonly HocPhanRepository _hpRepo = new HocPhanRepository();

        public ActionResult PLO(string maCTDT) { ViewBag.DsCTDT = _ctdt.LayDanhSachCTDT(); ViewBag.MaCTDTLoc = maCTDT ?? ""; return View(_r.LayDanhSachPLO(maCTDT)); }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult LuuPLO(bool IsNew, int? PLOId, string MaCTDT, string MaPLO, string NoiDungPLO, string MucCuNhan, string MucKySu, int ThuTu, string maCTDTLoc)
        { try { _r.LuuPLO(NguoiDungId, IsNew, PLOId, MaCTDT, MaPLO, NoiDungPLO, MucCuNhan, MucKySu, ThuTu); TempData["ThongBao"] = (IsNew ? "Đã thêm PLO " : "Đã sửa PLO ") + MaPLO + "."; } catch (Exception ex) { TempData["Loi"] = ex.Message; } return RedirectToAction("PLO", new { maCTDT = maCTDTLoc }); }
        [HttpPost] public ActionResult XoaPLO(int PLOId, string maCTDTLoc) { try { _r.XoaPLO(NguoiDungId, PLOId); TempData["ThongBao"] = "Đã xóa PLO."; } catch (Exception ex) { TempData["Loi"] = ex.Message; } return RedirectToAction("PLO", new { maCTDT = maCTDTLoc }); }

        /* Học phần chọn trên trang CLO có dạng "MãHP|MãCTĐT" vì mã học phần chỉ duy nhất trong một CTĐT */
        private static string TachMa(string giaTri, out string maCTDT)
        {
            maCTDT = null;
            if (string.IsNullOrEmpty(giaTri)) return giaTri;
            int i = giaTri.IndexOf('|');
            if (i < 0) return giaTri;
            maCTDT = giaTri.Substring(i + 1);
            return giaTri.Substring(0, i);
        }

        public ActionResult CLO(string maHocPhan)
        {
            string maCTDT, maHP = TachMa(maHocPhan, out maCTDT);
            ViewBag.DsHP = _hpRepo.LayDanhSach(NguoiDungId); ViewBag.MaHocPhanLoc = maHocPhan ?? "";
            return View(_r.LayDanhSachCLO(maHP, maCTDT));
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult LuuCLO(bool IsNew, int? CLOId, string MaHocPhan, string MaCLO, string MoTa, string MucCuNhan, string MucKySu, int NguongDat, string maHocPhanLoc)
        { try { string maCTDT, maHP = TachMa(MaHocPhan, out maCTDT); _r.LuuCLO(NguoiDungId, IsNew, CLOId, maHP, MaCLO, MoTa, MucCuNhan, MucKySu, NguongDat, maCTDT); TempData["ThongBao"] = (IsNew ? "Đã thêm CLO " : "Đã sửa CLO ") + MaCLO + "."; } catch (Exception ex) { TempData["Loi"] = ex.Message; } return RedirectToAction("CLO", new { maHocPhan = maHocPhanLoc }); }
        [HttpPost] public ActionResult XoaCLO(int CLOId, string maHocPhanLoc) { try { _r.XoaCLO(NguoiDungId, CLOId); TempData["ThongBao"] = "Đã xóa CLO."; } catch (Exception ex) { TempData["Loi"] = ex.Message; } return RedirectToAction("CLO", new { maHocPhan = maHocPhanLoc }); }

        public ActionResult MaTranCLOPLO() { ViewBag.DsCLO = _r.LayDanhSachCLO(null); ViewBag.DsCTDT = _ctdt.LayDanhSachCTDT(); return View(_r.LayDanhSachCLOPLO()); }
        [HttpPost] public ActionResult ThemLienKet(int CLOId, int PLOId) { try { _r.ThemLienKet(CLOId, PLOId); TempData["ThongBao"] = "Đã thêm liên kết CLO–PLO."; } catch (Exception ex) { TempData["Loi"] = ex.Message; } return RedirectToAction("MaTranCLOPLO"); }
        [HttpPost] public ActionResult XoaLienKet(int CLOId, int PLOId) { try { _r.XoaLienKet(CLOId, PLOId); TempData["ThongBao"] = "Đã xóa liên kết."; } catch (Exception ex) { TempData["Loi"] = ex.Message; } return RedirectToAction("MaTranCLOPLO"); }
        public JsonResult LayPLOTheoCLO(int cloId) { return Json(_r.LayPLOTheoCLO(cloId).Select(p => new { p.PLOId, p.MaPLO }), JsonRequestBehavior.AllowGet); }
    }
}