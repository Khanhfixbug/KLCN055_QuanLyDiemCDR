using System;
using System.Collections.Generic;
using System.Linq;
using System.Web.Mvc;
using KLCN055_QuanLyDiemCDR.Areas.TBM.Data.DTOs;
using KLCN055_QuanLyDiemCDR.Areas.TBM.Data.Repositories;
using KLCN055_QuanLyDiemCDR.Areas.TBM.Services;

namespace KLCN055_QuanLyDiemCDR.Areas.TBM.Controllers
{
    public class PhanCongController : TBMBaseController
    {
        private readonly PhanCongRepository _pcRepo = new PhanCongRepository();
        private readonly HocPhanService _hpSvc = new HocPhanService();

        public ActionResult Index(string maCTDT, string tenMon, int? HocPhanId)
        {
            // 1. Load danh sách CTĐT
            ViewBag.DsCTDT = _pcRepo.LayDanhSachCTDT(NguoiDungId);

            // 2. Load danh sách học phần (dùng HocPhanService như code gốc)
            //    Truyền maCTDT để lọc, các tham số khác để null
            var dsHP = _hpSvc.LayDanhSachFull(NguoiDungId, maCTDT, null, null, false);

            // 3. Lọc thêm theo tên môn nếu có nhập
            if (!string.IsNullOrEmpty(tenMon))
            {
                dsHP = dsHP.Where(h =>
                    h.TenMonHoc != null &&
                    h.TenMonHoc.IndexOf(tenMon, StringComparison.OrdinalIgnoreCase) >= 0
                ).ToList();
            }

            ViewBag.DsHP = dsHP;
            ViewBag.MaCTDTLoc = maCTDT ?? "";
            ViewBag.TenMonLoc = tenMon ?? "";
            ViewBag.HocPhanChon = HocPhanId;

            // 4. Load chi tiết nếu đã chọn HP
            if (HocPhanId.HasValue)
            {
                ViewBag.ThongTinHP = _pcRepo.LayThongTinHP(HocPhanId.Value, NguoiDungId);
                ViewBag.DsGV_DaPC = _pcRepo.LayGV_DaPhanCong(HocPhanId.Value, NguoiDungId);
                ViewBag.DsGV_BoMon = _pcRepo.LayGV_TheoHocPhan(HocPhanId.Value);
            }

            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult GanCNHP(int HocPhanId, int? GiangVienId, string maCTDT, string tenMon)
        {
            try
            {
                _pcRepo.GanCNHP(HocPhanId, GiangVienId, NguoiDungId);
                TempData["ThongBao"] = GiangVienId.HasValue
                    ? "Đã gán Chủ nhiệm học phần thành công."
                    : "Đã bỏ gán Chủ nhiệm học phần.";
            }
            catch (Exception ex)
            {
                TempData["Loi"] = ex.Message;
            }
            return RedirectToAction("Index", new { maCTDT = maCTDT, tenMon = tenMon, HocPhanId = HocPhanId });
        }
    }
}