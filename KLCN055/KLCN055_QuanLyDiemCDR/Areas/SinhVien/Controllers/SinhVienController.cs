using KLCN055_QuanLyDiemCDR.Areas.SinhVien.Data;
using KLCN055_QuanLyDiemCDR.Areas.SinhVien.Data.DTOs;
using KLCN055_QuanLyDiemCDR.Models;  // 👈 THÊM DÒNG NÀY (hoặc namespace bạn tìm được ở Bước 1)
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Web.Mvc;
using SVEntity = KLCN055_QuanLyDiemCDR.Models.SinhVien;
using KLCN055_QuanLyDiemCDR.Areas.SinhVien.Services;

namespace KLCN055_QuanLyDiemCDR.Areas.SinhVien.Controllers
{
    public class SinhVienController : Controller
    {
        private readonly QLDiemCDR_KLCN055Entities1 db = new QLDiemCDR_KLCN055Entities1();

        /* DTO phụ cho SqlQuery — tính điểm 2 nhóm + tổng kết từ cấu trúc động */
        private class DiemTongKetRow
        {
            public int LopHocPhanId { get; set; }
            public int SinhVienId { get; set; }
            public decimal? DiemQuaTrinh { get; set; }
            public decimal? DiemCuoiKy { get; set; }
            public decimal? DiemTongKetHe10 { get; set; }
        }

        private class KetLuanRow
        {
            public int LopHocPhanId { get; set; }
            public string KetLuan { get; set; }
        }

        protected override void OnActionExecuting(ActionExecutingContext filterContext)
        {
            var vt = Session["VaiTro"]?.ToString() ?? "";
            bool hopLe = Session["NguoiDungId"] != null
                && vt.Equals("SinhVien", StringComparison.OrdinalIgnoreCase);
            if (!hopLe)
            {
                filterContext.Result = new RedirectResult("~/Account/DangNhap");
                return;
            }
            base.OnActionExecuting(filterContext);
        }

        private SVEntity LaySinhVienHienTai()
        {
            string taiKhoan = Session["TaiKhoan"]?.ToString();
            if (string.IsNullOrEmpty(taiKhoan)) return null;
            return db.SinhViens.FirstOrDefault(s =>
                (s.NguoiDung != null && s.NguoiDung.TaiKhoan == taiKhoan) || s.MaSV == taiKhoan);
        }

        /* Điểm chữ theo thang 10 chuẩn tín chỉ */
        private static string DiemChuTuHe10(decimal d)
        {
            if (d >= 8.5m) return "A";
            if (d >= 7.0m) return "B";
            if (d >= 5.5m) return "C";
            if (d >= 4.0m) return "D";
            return "F";
        }

        // =====================================================================
        // TRANG CHỦ – KẾT QUẢ HỌC TẬP
        // [VÁ 1] Chỉ hiện điểm khi LopHocPhan.TrangThaiDuyetDiem = 4 (BCN đã công bố)
        // [VÁ 3] KHÔNG đọc 3 cột đã xóa của DiemGPA; QT/CK tính từ cấu trúc động
        // =====================================================================
        // POST: đánh dấu tất cả thông báo của sinh viên là đã đọc
        [HttpPost]
        public JsonResult DanhDauDaDoc()
        {
            KLCN055_QuanLyDiemCDR.Data.DbHelper.Sql("UPDATE ThongBaoNhacNho SET DaDoc = 1 WHERE NguoiDungId = @nd AND DaDoc = 0; SELECT @@ROWCOUNT",
                new SqlParameter("@nd", Convert.ToInt32(Session["NguoiDungId"])));
            return Json(new { success = true });
        }

        public ActionResult Index()
        {
            ViewBag.Title = "Kết quả học tập";

            var sinhVien = LaySinhVienHienTai();
            if (sinhVien == null)
                return View(Enumerable.Empty<DiemSinhVienViewModel>());

            ViewBag.ThongTinSV = sinhVien;
            int svId = sinhVien.SinhVienId;

            // Thông báo chưa đọc (VD: điểm lớp đã được công bố); lỗi thì bỏ qua, không chặn trang
            try
            {
                ViewBag.ThongBao = KLCN055_QuanLyDiemCDR.Data.DbHelper.Proc("sp_ThongBao_CuaNguoiDung",
                    new SqlParameter("@NguoiDungId", Convert.ToInt32(Session["NguoiDungId"])), new SqlParameter("@ChiChuaDoc", true));
            }
            catch (Exception ex) { KLCN055_QuanLyDiemCDR.Helpers.LogHeThong.GhiLoi(ex, "SinhVien_ThongBao"); }

            /* (1) Điểm Quá trình / Cuối kỳ / Tổng kết tính TRỰC TIẾP từ rubric (khớp sp_CapNhatDiemTongKet_LopHP):
                   bài he10 = Σđạt / Σmax × 10 (theo bài, không theo từng tiêu chí)
                   nhóm he10 = Σ(điểm bài × tỉ lệ bài) / Σ(tỉ lệ bài cùng nhóm)
                   tổng  he10 = Σ(đạt/max × tỉ lệ bài) / Σ(tỉ lệ bài) × 10          */
            var diemTk = db.Database.SqlQuery<DiemTongKetRow>(@"
                SELECT x.LopHocPhanId, x.SinhVienId,
                  ROUND(SUM(CASE WHEN x.MaLoaiNhom = 'QT' THEN x.Diems ELSE 0 END)
                      / NULLIF(SUM(CASE WHEN x.MaLoaiNhom = 'QT' THEN x.TyLe ELSE 0 END), 0) * 10, 2) AS DiemQuaTrinh,
                  ROUND(SUM(CASE WHEN x.MaLoaiNhom = 'CK' THEN x.Diems ELSE 0 END)
                      / NULLIF(SUM(CASE WHEN x.MaLoaiNhom = 'CK' THEN x.TyLe ELSE 0 END), 0) * 10, 2) AS DiemCuoiKy,
                  ROUND(SUM(x.Diems) / NULLIF(SUM(x.TyLe), 0) * 10, 2) AS DiemTongKetHe10
                FROM (
                  -- Mỗi bài: Σđạt / Σmax (thang 10 của bài) × tỉ lệ bài; gộp theo bài để bài nhiều tiêu chí không bị nhân trọng số
                  SELECT b.LopHocPhanId, dk.SinhVienId, n.MaLoaiNhom,
                         b.TiLePhanTram AS TyLe,
                         SUM(ISNULL(d.DiemDat, 0)) / NULLIF(SUM(ISNULL(t.DiemToiDa, 10)), 0) * b.TiLePhanTram AS Diems
                  FROM BaiKiemTra b
                  JOIN TieuChiChamDiem t  ON t.BaiKiemTraId  = b.BaiKiemTraId
                  LEFT JOIN NhomDanhGia n ON n.NhomDanhGiaId = b.NhomDanhGiaId
                  JOIN DangKyHocPhan dk   ON dk.LopHocPhanId = b.LopHocPhanId
                  LEFT JOIN DiemThanhPhan d ON d.TieuChiId = t.TieuChiId AND d.SinhVienId = dk.SinhVienId
                  WHERE dk.SinhVienId = @sv
                  GROUP BY b.BaiKiemTraId, b.LopHocPhanId, dk.SinhVienId, n.MaLoaiNhom, b.TiLePhanTram
                ) x
                GROUP BY x.LopHocPhanId, x.SinhVienId",
                new SqlParameter("@sv", svId))
                .GroupBy(r => r.LopHocPhanId)
                .ToDictionary(g => g.Key, g => g.First());

            /* (2) Danh sách lớp + GPA chính thức + kết quả CDR
                   (chỉ dùng cột CÒN TỒN TẠI trong model EF: DiemGPATongKet) */
            var rawQuery = (from lhp in db.LopHocPhans
                            where lhp.SinhViens.Any(s => s.SinhVienId == svId)
                            join hp in db.HocPhans on lhp.HocPhanId equals hp.HocPhanId
                            join gpa in db.DiemGPAs
                                on new { SV = svId, LHP = lhp.LopHocPhanId }
                                equals new { SV = gpa.SinhVienId, LHP = gpa.LopHocPhanId }
                                into gpaGroup
                            from gpa in gpaGroup.DefaultIfEmpty()
                            join cdr in db.KetQuaCDRHocPhans
                                on new { SV = svId, LHP = lhp.LopHocPhanId }
                                equals new { SV = cdr.SinhVienId, LHP = cdr.LopHocPhanId }
                                into cdrGroup
                            from cdr in cdrGroup.DefaultIfEmpty()
                            select new
                            {
                                hp.HocPhanId,
                                lhp.LopHocPhanId,
                                lhp.MaLopHP,
                                hp.TenMonHoc,
                                SoTinChi = hp.SoTinChi ?? 0,
                                HocKy = lhp.DanhMucHocKy.HocKy,
                                NamHoc = lhp.DanhMucHocKy.NamHoc,
                                TrangThaiDuyet = lhp.TrangThaiDuyetDiem,
                                DiemGPATongKet = gpa != null ? gpa.DiemGPATongKet : (decimal?)null,
                                GPATichLuy = cdr != null ? cdr.GPATichLuy : (decimal?)null,
                                KetQua = cdr != null ? cdr.KetQuaDatCDR : null
                            })
                            .OrderByDescending(x => x.NamHoc)
                            .ThenByDescending(x => x.HocKy)
                            .ThenBy(x => x.MaLopHP)
                            .AsEnumerable();

            /* (3) Lớp thi tập trung đã công bố điểm quá trình nhưng đợt thi chưa công bố */
            var choDiemThi = new HashSet<int>(db.Database.SqlQuery<int>(@"
                SELECT dk.LopHocPhanId FROM DangKyHocPhan dk
                WHERE dk.SinhVienId = @sv AND dbo.ufn_LopChoDiemThiTapTrung(dk.LopHocPhanId) = 1",
                new SqlParameter("@sv", svId)).ToList());

            /* (4) Kết luận học phần (QĐ 5396, Điều 12.6d) tính ở CSDL */
            var ketLuan = db.Database.SqlQuery<KetLuanRow>(@"
                SELECT dk.LopHocPhanId, dbo.ufn_KetLuanHocPhan(dk.LopHocPhanId, dk.SinhVienId) AS KetLuan
                FROM DangKyHocPhan dk WHERE dk.SinhVienId = @sv",
                new SqlParameter("@sv", svId)).ToList()
                .GroupBy(r => r.LopHocPhanId).ToDictionary(g => g.Key, g => g.First().KetLuan);

            var danhSachDiem = rawQuery.Select(x =>
            {
                bool daCongBo = x.TrangThaiDuyet == 4;      // chốt nghiệp vụ: BCN đã công bố
                bool choThi = daCongBo && choDiemThi.Contains(x.LopHocPhanId);
                DiemTongKetRow tk;
                diemTk.TryGetValue(x.LopHocPhanId, out tk);

                /* Ưu tiên điểm tổng kết CHÍNH THỨC (DiemGPA sau TBM ký);
                   chưa có thì dùng điểm tính sống từ rubric. Chờ điểm thi: chưa có tổng kết */
                decimal? tongKet = daCongBo && !choThi
                    ? (x.DiemGPATongKet ?? (tk != null ? tk.DiemTongKetHe10 : (decimal?)null))
                    : (decimal?)null;

                return new DiemSinhVienViewModel
                {
                    HocPhanId = x.HocPhanId,
                    LopHocPhanId = x.LopHocPhanId,
                    MaLopHP = x.MaLopHP,
                    TenMonHoc = x.TenMonHoc,
                    SoTinChi = x.SoTinChi,
                    HocKy = x.HocKy.ToString(),
                    NamHoc = x.NamHoc,
                    /* Che điểm phía server khi chưa công bố */
                    DiemQuaTrinh = daCongBo && tk != null ? tk.DiemQuaTrinh : (decimal?)null,
                    DiemCuoiKy = daCongBo && !choThi && tk != null ? tk.DiemCuoiKy : (decimal?)null,
                    DiemGPATongKet = tongKet,
                    DiemChu = tongKet.HasValue ? DiemChuTuHe10(tongKet.Value) : null,
                    GPATichLuy = daCongBo && !choThi ? x.GPATichLuy : (decimal?)null,
                    KetQuaDatCDR = !daCongBo ? "Chưa công bố"
                                 : choThi ? "Chờ điểm thi tập trung"
                                 : (string.IsNullOrEmpty(x.KetQua) ? "Chưa có kết quả" : x.KetQua),
                    KetLuanHocPhan = daCongBo && !choThi && ketLuan.ContainsKey(x.LopHocPhanId) ? ketLuan[x.LopHocPhanId] : null,
                    DaCongBo = daCongBo,
                    ChoDiemThi = choThi
                };
            }).ToList();

            return View(danhSachDiem);
        }

        // =====================================================================
        // CHI TIẾT CDR THEO HỌC PHẦN
        // [VÁ 1] chặn khi chưa công bố · [VÁ 2] ngưỡng theo NguongDatPhanTram
        // =====================================================================
        public ActionResult ChiTiet(int lopHocPhanId)
        {
            var sinhVien = LaySinhVienHienTai();
            if (sinhVien == null)
                return RedirectToAction("Index");

            bool coDangKy = db.LopHocPhans
                .Any(l => l.LopHocPhanId == lopHocPhanId
                       && l.SinhViens.Any(s => s.SinhVienId == sinhVien.SinhVienId));
            if (!coDangKy)
                return new HttpStatusCodeResult(403, "Bạn không thuộc lớp học phần này.");

            var lopHP = db.LopHocPhans.FirstOrDefault(l => l.LopHocPhanId == lopHocPhanId);
            if (lopHP == null)
                return HttpNotFound();

            if (lopHP.TrangThaiDuyetDiem != 4)
            {
                TempData["Loi"] = "Điểm chưa được BCN Khoa công bố – sinh viên chưa được xem.";
                return RedirectToAction("Index");
            }

            // Kết quả CLO/CĐR chỉ đủ khi đã có điểm thi tập trung
            if (db.Database.SqlQuery<bool>("SELECT dbo.ufn_LopChoDiemThiTapTrung(@lop)",
                    new SqlParameter("@lop", lopHocPhanId)).FirstOrDefault())
            {
                TempData["Loi"] = "Học phần thi tập trung: kết quả CĐR có sau khi BCN Khoa công bố điểm thi.";
                return RedirectToAction("Index");
            }

            ViewBag.TenMonHoc = lopHP.HocPhan.TenMonHoc;
            ViewBag.MaLopHP = lopHP.MaLopHP;
            ViewBag.ThongTinSV = sinhVien;

            var dsCLO = db.CLOes
                .Where(c => c.HocPhanId == lopHP.HocPhanId)
                .OrderBy(c => c.MaCLO)
                .ToList();

            var dsKQ = db.KetQuaCLOes
                .Where(k => k.SinhVienId == sinhVien.SinhVienId && k.LopHocPhanId == lopHocPhanId)
                .ToList();

            var model = dsCLO.Select(c =>
            {
                var kq = dsKQ.FirstOrDefault(k => k.CLOId == c.CLOId);
                var dsPLO = c.PLOes.Select(p => p.MaPLO).ToList();

                int? nguongPhanTram = c.NguongDatPhanTram > 0 ? c.NguongDatPhanTram : 40;
                decimal? nguongHe10 = nguongPhanTram / 10m;

                return new ChiTietCDRViewModel
                {
                    MaCLO = c.MaCLO,
                    MoTaCLO = c.MoTa,
                    DanhSachPLO = dsPLO.Any() ? string.Join(", ", dsPLO) : "—",
                    MucNangLuc = c.MucNangLuc,
                    DiemTrungBinhCLO = kq != null ? (decimal?)kq.DiemTrungBinhCLO : null,
                    NguongDatPhanTram = nguongPhanTram ?? 40,
                    KetQua = kq == null ? "Chưa có điểm"
                           : (kq.DiemTrungBinhCLO >= nguongHe10 ? "ĐẠT" : "KHÔNG ĐẠT")
                };
            }).ToList();

            return View(model);
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing) db.Dispose();
            base.Dispose(disposing);
        }
    }
}