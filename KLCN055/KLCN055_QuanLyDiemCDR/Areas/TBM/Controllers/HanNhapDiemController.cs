using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Web.Mvc;
using KLCN055_QuanLyDiemCDR.Areas.GiangVien.Services;
using KLCN055_QuanLyDiemCDR.Areas.TBM.Data.Repositories;

namespace KLCN055_QuanLyDiemCDR.Areas.TBM.Controllers
{
    /// <summary>TBM đặt hạn nhập điểm cho các lớp học phần của bộ môn (phục vụ email và cảnh báo nhắc hạn).</summary>
    public class HanNhapDiemController : TBMBaseController
    {
        private readonly HanNhapDiemRepository _repo = new HanNhapDiemRepository();

        public ActionResult Index(int? hocKyId)
        {
            var dsHocKy = _repo.LayDanhSachHocKy();
            if (!hocKyId.HasValue)
            {
                // mặc định: học kỳ mới nhất có lớp của bộ môn (danh sách đã sắp mới nhất trước)
                var tatCa = _repo.LayDanhSachLop(NguoiDungId, null);
                hocKyId = tatCa.Count > 0 ? tatCa[0].HocKyId : (dsHocKy.Count > 0 ? dsHocKy[0].HocKyId : (int?)null);
            }
            ViewBag.DsHocKy = dsHocKy;
            ViewBag.HocKyId = hocKyId;
            ViewBag.DsLop = _repo.LayDanhSachLop(NguoiDungId, hocKyId);
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Dat(int lopHocPhanId, string han, int? hocKyId)
        {
            try
            {
                DateTime? ngay = ParseNgay(han);
                _repo.DatHan(NguoiDungId, lopHocPhanId, ngay);
                TempData["ThongBao"] = ngay.HasValue
                    ? "Đã đặt hạn nhập điểm " + ngay.Value.ToString("dd/MM/yyyy") + " cho lớp."
                    : "Đã xóa hạn nhập điểm của lớp.";
            }
            catch (Exception ex) { TempData["Loi"] = ex.Message; }
            return RedirectToAction("Index", new { hocKyId });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult DatHangLoat(int hocKyId, string han, bool? ghiDe)
        {
            try
            {
                DateTime? ngay = ParseNgay(han);
                if (!ngay.HasValue) throw new Exception("Chưa chọn ngày hạn nhập điểm.");
                int so = _repo.DatHanHangLoat(NguoiDungId, hocKyId, ngay.Value, ghiDe == true);
                TempData["ThongBao"] = "Đã đặt hạn " + ngay.Value.ToString("dd/MM/yyyy") + " cho " + so + " lớp.";
            }
            catch (Exception ex) { TempData["Loi"] = ex.Message; }
            return RedirectToAction("Index", new { hocKyId });
        }

        /// <summary>Gửi ngay email nhắc hạn cho giảng viên các lớp của bộ môn (không chờ giờ gửi tự động).</summary>
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult GuiEmailNgay(int? hocKyId)
        {
            try
            {
                var lopBoMon = new HashSet<int>(_repo.LayDanhSachLop(NguoiDungId, null).Select(l => l.LopHocPhanId));
                bool coLoi;
                string tb = new EmailNhacHanService().GuiNgayVaBaoKetQua(lopBoMon, out coLoi);
                TempData[coLoi ? "Loi" : "ThongBao"] = tb;
            }
            catch (Exception ex) { TempData["Loi"] = ex.Message; }
            return RedirectToAction("Index", new { hocKyId });
        }

        private static DateTime? ParseNgay(string s)
        {
            if (string.IsNullOrWhiteSpace(s)) return null;
            DateTime d;
            if (!DateTime.TryParseExact(s.Trim(), "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out d))
                throw new Exception("Ngày không hợp lệ.");
            return d.Date;
        }
    }
}
