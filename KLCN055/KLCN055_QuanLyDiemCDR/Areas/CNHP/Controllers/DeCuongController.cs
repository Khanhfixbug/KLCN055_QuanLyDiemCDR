using KLCN055_QuanLyDiemCDR.Areas.CNHP.Data.DTOs;
using KLCN055_QuanLyDiemCDR.Areas.CNHP.Data.Repositories;
using KLCN055_QuanLyDiemCDR.Areas.CNHP.Helpers;
using KLCN055_QuanLyDiemCDR.Areas.CNHP.Services;
using KLCN055_QuanLyDiemCDR.Repositories;
using KLCN055_QuanLyDiemCDR.Services;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web.Mvc;

namespace KLCN055_QuanLyDiemCDR.Areas.CNHP.Controllers
{
    public class DeCuongController : CNHPBaseController
    {
        private readonly IDeCuongService _svc = new DeCuongService();
        private readonly ITemplateService _tplSvc = new TemplateService();

        private void KiemTraQuyenTheoHocPhan(int hocPhanId)
            => _hpSvc.KiemTraQuyenCNHP(hocPhanId, NguoiDungIdHienTai);

        private void KiemTraQuyenTheoDeCuong(int deCuongId)
            => KiemTraQuyenTheoHocPhan(_svc.LayHocPhanIdTheoDeCuong(deCuongId));

        private Dictionary<string, string> LayMaTranTBM(int hocPhanId)
        {
            try
            {
                return _svc.LayMaTranPLO(hocPhanId);
            }
            catch
            {
                return new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
            }
        }

        private static List<string> SinhOptionsMucDo(string kyHieu)
        {
            var ds = new List<string>();
            if (string.IsNullOrWhiteSpace(kyHieu) || kyHieu.Length < 2) return ds;
            var chu = kyHieu.Substring(0, 1);
            int max;
            if (!int.TryParse(kyHieu.Substring(1), out max)) return ds;

            int gioiHan;
            switch (chu.ToUpperInvariant())
            {
                case "C": gioiHan = 6; break;
                case "P": gioiHan = 6; break;
                case "A": gioiHan = 6; break;
                case "R": gioiHan = 6; break;
                default: gioiHan = 6; break;
            }
            if (max > gioiHan) max = gioiHan;

            for (int i = 1; i <= max; i++) ds.Add(chu + i);
            return ds;
        }

        private Dictionary<string, List<string>> SinhMaTranOptions(
            int hocPhanId,
            out Dictionary<string, string> maTran)
        {
            maTran = LayMaTranTBM(hocPhanId);
            return maTran.ToDictionary(
                kv => kv.Key,
                kv => SinhOptionsMucDo(kv.Value),
                StringComparer.OrdinalIgnoreCase);
        }

        /// <summary>Danh sách mã PLO học phần đóng góp, lấy từ ma trận PLO (view dùng cho cột ánh xạ CLO-PLO).</summary>
        private static List<PloSimpleDTO> DanhSachPLO(Dictionary<string, string> maTran)
        {
            return maTran.Keys.Where(k => !string.IsNullOrWhiteSpace(k))
                .OrderBy(k => k, StringComparer.OrdinalIgnoreCase)
                .Select(k => new PloSimpleDTO { MaPLO = k, MoTa = "" }).ToList();
        }

        /// <summary>Kiểm tra phía server trước khi gửi duyệt (giao diện cũng kiểm nhưng có thể bị bỏ qua).</summary>
        private static void KiemTraDeCuongTruocKhiGui(DeCuongDTO dto)
        {
            if (dto == null) throw new BusinessException("Dữ liệu đề cương rỗng.");
            if (string.IsNullOrWhiteSpace(dto.MoTaHocPhan))
                throw new BusinessException("Mục 1: Mô tả học phần không được để trống.");
            foreach (var c in dto.CLOs ?? new List<CLODTO>())
            {
                if (string.IsNullOrWhiteSpace(c.MoTaCLO))
                    throw new BusinessException("Mục 2: CLO " + c.MaCLO + " chưa có mô tả.");
                if (c.NguongDatPhanTram < 1 || c.NguongDatPhanTram > 100)
                    throw new BusinessException("Mục 2: Ngưỡng đạt của CLO " + c.MaCLO + " phải từ 1 đến 100%.");
            }
            var chuongs = dto.Chuongs ?? new List<ChuongDTO>();
            if (chuongs.Count == 0) throw new BusinessException("Mục 3: Chưa có chương học nào.");
            int lt = 0, th = 0;
            for (int i = 0; i < chuongs.Count; i++)
            {
                if (string.IsNullOrWhiteSpace(chuongs[i].TenChuong))
                    throw new BusinessException("Mục 3: Chương " + (i + 1) + " chưa có tên.");
                lt += chuongs[i].SoTietLyThuyet ?? 0;
                th += chuongs[i].SoTietTH ?? 0;
            }
            int ltCan = (dto.SoTinChiLyThuyet ?? 0) * 15, thCan = (dto.SoTinChiThucHanh ?? 0) * 30;
            if (lt != ltCan || th != thCan)
                throw new BusinessException("Mục 3: Tổng tiết các chương (LT=" + lt + ", TH=" + th
                    + ") không khớp số tín chỉ (cần LT=" + ltCan + ", TH=" + thCan + ").");
        }

        public ActionResult Index(int hocPhanId)
        {
            try
            {
                KiemTraQuyenTheoHocPhan(hocPhanId);
                var dto = _svc.LayTheoHocPhan(hocPhanId);
                ViewBag.NguoiDungHienTai = NguoiDungIdHienTai;
                ViewBag.LaMoi = (dto.DeCuongId == 0);

                try
                {
                    var hpRepo = new HocPhanRepository();
                    ViewBag.DanhSachMonKhac = hpRepo.LayMonKhacCungCTDT(hocPhanId);
                }
                catch { ViewBag.DanhSachMonKhac = new List<HocPhanDTO>(); }

                Dictionary<string, string> maTran;
                ViewBag.MaTranOptions = SinhMaTranOptions(hocPhanId, out maTran);
                ViewBag.MaTranTran = maTran;
                ViewBag.DanhSachPLO = DanhSachPLO(maTran);

                try { ViewBag.Template = _tplSvc.LayTemplate(hocPhanId); }
                catch (BusinessException) { ViewBag.Template = null; }
                return View(dto);
            }
            catch (BusinessException ex)
            {
                TempData["Loi"] = ex.Message;
                return RedirectToAction("Index", "HocPhan");
            }
        }

        public JsonResult Lay(int hocPhanId)
        {
            try
            {
                KiemTraQuyenTheoHocPhan(hocPhanId);

                Dictionary<string, string> maTran;
                var options = SinhMaTranOptions(hocPhanId, out maTran);

                return Json(new
                {
                    success = true,
                    data = _svc.LayTheoHocPhan(hocPhanId),
                    maTranOptions = options,
                    maTranTran = maTran,
                    danhSachPLO = DanhSachPLO(maTran)
                }, JsonRequestBehavior.AllowGet);
            }
            catch (BusinessException ex) { return ThatBai(ex.Message); }
        }

        [HttpPost]
        public JsonResult Luu(DeCuongDTO dto)
        {
            try
            {
                if (dto == null || dto.HocPhanId <= 0)
                    return ThatBai("Dữ liệu đề cương không hợp lệ.");
                KiemTraQuyenTheoHocPhan(dto.HocPhanId);
                _svc.Luu(dto, NguoiDungIdHienTai);
                return Json(new { success = true, message = "Đã lưu đề cương và danh sách CLO." });
            }
            catch (BusinessException ex) { return ThatBai(ex.Message); }
        }

        [HttpPost]
        public JsonResult GuiDuyet(int deCuongId, string ghiChu = null)
        {
            try
            {
                KiemTraQuyenTheoDeCuong(deCuongId);
                KiemTraDeCuongTruocKhiGui(_svc.LayTheoHocPhan(_svc.LayHocPhanIdTheoDeCuong(deCuongId)));
                _svc.GuiDuyet(deCuongId, NguoiDungIdHienTai, ghiChu);
                return Json(new { success = true, message = "Đã gửi đề cương lên TBM xem xét & ký duyệt." });
            }
            catch (BusinessException ex) { return ThatBai(ex.Message); }
        }

        [HttpPost]
        public JsonResult MoLaiChinhSua(int deCuongId)
        {
            try
            {
                KiemTraQuyenTheoDeCuong(deCuongId);
                _svc.MoLaiChinhSua(deCuongId, NguoiDungIdHienTai);
                return Json(new { success = true, message = "Đã mở lại đề cương để chỉnh sửa." });
            }
            catch (BusinessException ex) { return ThatBai(ex.Message); }
        }

        public JsonResult LichSuDuyet(int deCuongId)
        {
            try
            {
                KiemTraQuyenTheoDeCuong(deCuongId);
                return Json(new { success = true, data = _svc.LayLichSuDuyet(deCuongId) },
                            JsonRequestBehavior.AllowGet);
            }
            catch (BusinessException ex) { return ThatBai(ex.Message); }
        }

        public ActionResult XuatWord(int deCuongId)
        {
            try
            {
                KiemTraQuyenTheoDeCuong(deCuongId);
                var dl = _svc.LayDuLieuXuatDeCuong(deCuongId, NguoiDungIdHienTai);

                var bytes = WordExportRepository.TaoBytes(dl);

                var fileName = $"DeCuong_{dl.MaHocPhan}_Lan{dl.LanPheDuyet}.docx";
                return File(bytes,
                    "application/vnd.openxmlformats-officedocument.wordprocessingml.document",
                    fileName);
            }
            catch (BusinessException ex)
            {
                TempData["Loi"] = ex.Message;
                try { return RedirectToAction("Index", new { hocPhanId = _svc.LayHocPhanIdTheoDeCuong(deCuongId) }); }
                catch { return RedirectToAction("Index", "HocPhan"); }
            }
            catch (Exception ex)
            {
                TempData["Loi"] = "Không xuất được file Word: " + ex.Message;
                try { return RedirectToAction("Index", new { hocPhanId = _svc.LayHocPhanIdTheoDeCuong(deCuongId) }); }
                catch { return RedirectToAction("Index", "HocPhan"); }
            }
        }

        [HttpPost]
        public JsonResult LuuKhung(DeCuongDTO dto)
        {
            try
            {
                if (dto == null || dto.HocPhanId <= 0) return ThatBai("Dữ liệu không hợp lệ.");
                KiemTraQuyenTheoHocPhan(dto.HocPhanId);
                var id = _svc.LuuKhung(dto, NguoiDungIdHienTai);
                return Json(new { success = true, message = "Đã lưu thông tin chung.", deCuongId = id });
            }
            catch (BusinessException ex) { return ThatBai(ex.Message); }
        }

        [HttpPost]
        public JsonResult LuuCLO(int hocPhanId, List<CLODTO> clos)
        {
            try
            {
                KiemTraQuyenTheoHocPhan(hocPhanId);
                var ds = _svc.LuuCLO(hocPhanId, clos, NguoiDungIdHienTai);
                return Json(new { success = true, message = "Đã lưu CLO & ánh xạ PLO.", data = ds });
            }
            catch (BusinessException ex) { return ThatBai(ex.Message); }
        }

        [HttpPost]
        public JsonResult LuuChuong(int hocPhanId, List<ChuongDTO> chuongs)
        {
            try
            {
                KiemTraQuyenTheoHocPhan(hocPhanId);
                _svc.LuuChuong(hocPhanId, chuongs, NguoiDungIdHienTai);
                return Json(new { success = true, message = "Đã lưu chương học." });
            }
            catch (BusinessException ex) { return ThatBai(ex.Message); }
        }

        [HttpPost]
        public JsonResult LuuPhuongPhap(int hocPhanId, List<PhuongPhapDTO> phuongPhaps)
        {
            try
            {
                KiemTraQuyenTheoHocPhan(hocPhanId);
                _svc.LuuPhuongPhap(hocPhanId, phuongPhaps, NguoiDungIdHienTai);
                return Json(new { success = true, message = "Đã lưu phương pháp dạy & học." });
            }
            catch (BusinessException ex) { return ThatBai(ex.Message); }
        }

        [HttpPost]
        public JsonResult LuuTaiLieu(int hocPhanId, List<TaiLieuDTO> taiLieus)
        {
            try
            {
                KiemTraQuyenTheoHocPhan(hocPhanId);
                _svc.LuuTaiLieu(hocPhanId, taiLieus, NguoiDungIdHienTai);
                return Json(new { success = true, message = "Đã lưu tài liệu học liệu." });
            }
            catch (BusinessException ex) { return ThatBai(ex.Message); }
        }

        public JsonResult XuatJson(int deCuongId)
        {
            try
            {
                KiemTraQuyenTheoDeCuong(deCuongId);
                var dl = _svc.LayDuLieuXuatDeCuong(deCuongId, NguoiDungIdHienTai);
                return Json(new { success = true, data = dl }, JsonRequestBehavior.AllowGet);
            }
            catch (BusinessException ex) { return ThatBai(ex.Message); }
        }

        public ActionResult KiemTraTemplate()
        {
            var sb = new System.Text.StringBuilder();
            foreach (var c in WordExportRepository.UngVienDuongDanTemplate())
                sb.AppendLine(c + "   =>   " + (System.IO.File.Exists(c) ? "TÌM THẤY" : "không tồn tại"));
            sb.AppendLine("Đang dùng: " + (WordExportRepository.DuongDanTemplate() ?? "(fallback builder)"));
            return Content(sb.ToString(), "text/plain");
        }

        public JsonResult DanhSachGiangVienGan(int hocPhanId)
        {
            try
            {
                KiemTraQuyenTheoHocPhan(hocPhanId);
                return Json(new { success = true, data = _svc.LayGiangVienCoTheGan(hocPhanId) },
                            JsonRequestBehavior.AllowGet);
            }
            catch (BusinessException ex) { return ThatBai(ex.Message); }
        }

        [HttpPost]
        public JsonResult GanGiangVien(int hocPhanId, List<int> giangVienIds)
        {
            try
            {
                KiemTraQuyenTheoHocPhan(hocPhanId);
                _svc.GanGiangVienVaoDeCuong(hocPhanId, giangVienIds, NguoiDungIdHienTai);
                return Json(new { success = true, message = "Đã lưu danh sách giảng viên của đề cương." });
            }
            catch (BusinessException ex) { return ThatBai(ex.Message); }
        }

        public JsonResult TimKiemGiangVien(int hocPhanId, string tuKhoa)
        {
            try
            {
                KiemTraQuyenTheoHocPhan(hocPhanId);
                return Json(new { success = true, data = _svc.TimKiemGiangVien(hocPhanId, tuKhoa ?? "") },
                            JsonRequestBehavior.AllowGet);
            }
            catch (BusinessException ex) { return ThatBai(ex.Message); }
        }
    }
}