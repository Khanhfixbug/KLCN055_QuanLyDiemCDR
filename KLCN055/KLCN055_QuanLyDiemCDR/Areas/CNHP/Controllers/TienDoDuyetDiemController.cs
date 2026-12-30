using System;
using System.Data;
using System.Data.SqlClient;
using System.Web.Mvc;
using KLCN055_QuanLyDiemCDR.Data;

namespace KLCN055_QuanLyDiemCDR.Areas.CNHP.Controllers
{
    /// <summary>CNHP theo dõi và xử lý duyệt điểm các lớp của học phần mình làm chủ nhiệm.
    /// Luồng: 0 GV nhập → 1 GV chốt → 2 CNHP tổng hợp gửi TBM → 3 TBM duyệt → 4 BCN công bố.
    /// CNHP tổng hợp theo học phần + học kỳ, và duyệt yêu cầu GV xin mở lại nhập điểm (lớp ở 1).</summary>
    public class TienDoDuyetDiemController : CNHPBaseController
    {
        private const string DkCNHP = "dbo.ufn_LaCNHPCuaHocPhan(@nd, hp.HocPhanId) = 1";

        // GET /CNHP/TienDoDuyetDiem
        public ActionResult Index()
        {
            var nd = new SqlParameter("@nd", NguoiDungIdHienTai);
            ViewBag.DsHocPhan = DbHelper.Sql(@"
                SELECT hp.HocPhanId, hp.MaHocPhan, hp.TenMonHoc, c.MaCTDT,
                       COUNT(l.LopHocPhanId) AS TongSoLop,
                       ISNULL(SUM(CASE WHEN l.TrangThaiDuyetDiem = 0 THEN 1 ELSE 0 END), 0) AS SoLopDangNhap,
                       ISNULL(SUM(CASE WHEN l.TrangThaiDuyetDiem = 1 THEN 1 ELSE 0 END), 0) AS SoLopChoTongHop,
                       ISNULL(SUM(CASE WHEN l.TrangThaiDuyetDiem = 2 THEN 1 ELSE 0 END), 0) AS SoLopChoTBM,
                       ISNULL(SUM(CASE WHEN l.TrangThaiDuyetDiem = 3 THEN 1 ELSE 0 END), 0) AS SoLopChoBCN,
                       ISNULL(SUM(CASE WHEN l.TrangThaiDuyetDiem = 4 THEN 1 ELSE 0 END), 0) AS SoLopDaCongBo,
                       (SELECT COUNT(*) FROM YeuCauMoLaiNhapDiem y JOIN LopHocPhan l2 ON l2.LopHocPhanId = y.LopHocPhanId
                        WHERE l2.HocPhanId = hp.HocPhanId AND y.TrangThai = 0) AS SoYeuCauMoLai
                FROM HocPhan hp
                JOIN ChuongTrinhDaoTao c ON c.CTDTId = hp.CTDTId
                LEFT JOIN LopHocPhan l ON l.HocPhanId = hp.HocPhanId
                WHERE " + DkCNHP + @"
                GROUP BY hp.HocPhanId, hp.MaHocPhan, hp.TenMonHoc, c.MaCTDT
                ORDER BY c.MaCTDT, hp.MaHocPhan", nd);
            // Lớp còn đang nhập điểm đã quá hạn hoặc còn ≤ 3 ngày tới hạn nhập điểm (TBM đặt)
            ViewBag.DsCanhBao = DbHelper.Sql(@"
                SELECT l.LopHocPhanId, l.MaLopHP, hp.MaHocPhan, hp.TenMonHoc, l.HanNhapDiem,
                       DATEDIFF(DAY, CAST(GETDATE() AS DATE), l.HanNhapDiem) AS SoNgayConLai
                FROM LopHocPhan l JOIN HocPhan hp ON hp.HocPhanId = l.HocPhanId
                WHERE l.TrangThaiDuyetDiem = 0 AND l.HanNhapDiem IS NOT NULL
                  AND l.HanNhapDiem <= DATEADD(DAY, 3, CAST(GETDATE() AS DATE)) AND " + DkCNHP + @"
                ORDER BY l.HanNhapDiem, l.MaLopHP", new SqlParameter("@nd", NguoiDungIdHienTai));
            return View();
        }

        // GET /CNHP/TienDoDuyetDiem/ChiTiet?hocPhanId=X
        public ActionResult ChiTiet(int? hocPhanId)
        {
            if (!hocPhanId.HasValue) return RedirectToAction("Index");
            var hp = DbHelper.Sql("SELECT hp.MaHocPhan, hp.TenMonHoc FROM HocPhan hp WHERE hp.HocPhanId = @hp AND " + DkCNHP,
                new SqlParameter("@hp", hocPhanId.Value), new SqlParameter("@nd", NguoiDungIdHienTai));
            if (hp.Rows.Count == 0)
            {
                TempData["Loi"] = "Bạn không phải chủ nhiệm của học phần này.";
                return RedirectToAction("Index");
            }
            ViewBag.HocPhanId = hocPhanId.Value;
            ViewBag.MaHocPhan = hp.Rows[0]["MaHocPhan"];
            ViewBag.TenMonHoc = hp.Rows[0]["TenMonHoc"];
            ViewBag.DsLop = DbHelper.Sql(@"
                SELECT l.LopHocPhanId, l.MaLopHP, l.HocKyId, hk.HocKy, hk.NamHoc, l.TrangThaiDuyetDiem, l.HanNhapDiem,
                       l.NgayGuiDuyet, l.NgayCNHPTongHop, l.NgayDuyet, l.NgayCongBo, l.GhiChuTuChoi,
                       (SELECT COUNT(*) FROM DangKyHocPhan d WHERE d.LopHocPhanId = l.LopHocPhanId) AS SiSo,
                       (SELECT STRING_AGG(nd.HoTen, ', ') FROM PhanCongGiangDay pc
                          JOIN GiangVien gv ON gv.GiangVienId = pc.GiangVienId
                          JOIN NguoiDung nd ON nd.NguoiDungId = gv.NguoiDungId
                        WHERE pc.LopHocPhanId = l.LopHocPhanId) AS GiangVien
                FROM LopHocPhan l JOIN DanhMucHocKy hk ON hk.HocKyId = l.HocKyId
                WHERE l.HocPhanId = @hp
                ORDER BY hk.NamHoc DESC, hk.HocKy DESC, l.MaLopHP", new SqlParameter("@hp", hocPhanId.Value));
            var yc = DbHelper.Proc("sp_CNHP_DanhSachYeuCauMoLai",
                new SqlParameter("@NguoiDungId", NguoiDungIdHienTai), new SqlParameter("@TrangThai", (object)0));
            ViewBag.DsYeuCau = LocTheoHocPhan(yc, Convert.ToString(hp.Rows[0]["MaHocPhan"]));
            return View();
        }

        // GET /CNHP/TienDoDuyetDiem/DiemLop?lopHocPhanId=X — CNHP xem chi tiết điểm một lớp của học phần mình (chỉ xem)
        public ActionResult DiemLop(int? lopHocPhanId)
        {
            if (!lopHocPhanId.HasValue) return RedirectToAction("Index");
            var lop = DbHelper.Sql(@"
                SELECT l.LopHocPhanId, l.MaLopHP, l.TrangThaiDuyetDiem, hp.HocPhanId, hp.MaHocPhan, hp.TenMonHoc,
                       hp.SoTinChi, ISNULL(hp.LaHocPhanCotLoi, 0) AS LaHocPhanCotLoi, hk.HocKy, hk.NamHoc,
                       (SELECT STRING_AGG(nd.HoTen, ', ') FROM PhanCongGiangDay pc
                          JOIN GiangVien gv ON gv.GiangVienId = pc.GiangVienId
                          JOIN NguoiDung nd ON nd.NguoiDungId = gv.NguoiDungId
                        WHERE pc.LopHocPhanId = l.LopHocPhanId) AS GiangVien
                FROM LopHocPhan l
                JOIN HocPhan hp ON hp.HocPhanId = l.HocPhanId
                JOIN DanhMucHocKy hk ON hk.HocKyId = l.HocKyId
                WHERE l.LopHocPhanId = @l AND " + DkCNHP,
                new SqlParameter("@l", lopHocPhanId.Value), new SqlParameter("@nd", NguoiDungIdHienTai));
            if (lop.Rows.Count == 0)
            {
                TempData["Loi"] = "Bạn không phải chủ nhiệm học phần của lớp này.";
                return RedirectToAction("Index");
            }
            ViewBag.Lop = lop.Rows[0];

            // Bảng điểm từng SV: QT/CK/tổng kết, điểm chữ, kết luận học phần (QĐ 5396), kết quả đạt CĐR
            ViewBag.BangDiem = DbHelper.Sql(@"
                SELECT sv.SinhVienId, sv.MaSV, LTRIM(ISNULL(sv.HoLot, '') + ' ' + sv.Ten) AS HoTen, sv.Lop,
                       g.DiemQuaTrinh, g.DiemCuoiKy, g.DiemGPATongKet AS DiemTongKet,
                       CASE WHEN g.DiemGPATongKet IS NULL THEN '-'
                            WHEN g.DiemGPATongKet >= 8.5 THEN 'A' WHEN g.DiemGPATongKet >= 7.0 THEN 'B'
                            WHEN g.DiemGPATongKet >= 5.5 THEN 'C' WHEN g.DiemGPATongKet >= 4.0 THEN 'D'
                            ELSE 'F' END AS DiemChu,
                       dbo.ufn_KetLuanHocPhan(dk.LopHocPhanId, sv.SinhVienId) AS KetLuan,
                       k.KetQuaDatCDR
                FROM DangKyHocPhan dk
                JOIN SinhVien sv ON sv.SinhVienId = dk.SinhVienId
                LEFT JOIN DiemGPA g ON g.SinhVienId = sv.SinhVienId AND g.LopHocPhanId = dk.LopHocPhanId
                LEFT JOIN KetQuaCDRHocPhan k ON k.SinhVienId = sv.SinhVienId AND k.LopHocPhanId = dk.LopHocPhanId
                WHERE dk.LopHocPhanId = @l
                ORDER BY sv.Ten, sv.HoLot, sv.MaSV", new SqlParameter("@l", lopHocPhanId.Value));

            // Các bài kiểm tra của lớp (cột) và điểm từng bài quy thang 10 của từng SV
            ViewBag.DsBai = DbHelper.Sql(@"
                SELECT b.BaiKiemTraId, b.TenBaiKiemTra, b.TiLePhanTram, n.TenNhom
                FROM BaiKiemTra b LEFT JOIN NhomDanhGia n ON n.NhomDanhGiaId = b.NhomDanhGiaId
                WHERE b.LopHocPhanId = @l
                ORDER BY n.ThuTu, b.ThuTu, b.BaiKiemTraId", new SqlParameter("@l", lopHocPhanId.Value));
            ViewBag.DiemBai = DbHelper.Sql(@"
                SELECT d.SinhVienId, b.BaiKiemTraId,
                       CAST(ROUND(SUM(d.DiemDat) / NULLIF(SUM(t.DiemToiDa), 0) * 10, 2) AS DECIMAL(5,2)) AS Diem10
                FROM BaiKiemTra b
                JOIN TieuChiChamDiem t ON t.BaiKiemTraId = b.BaiKiemTraId
                JOIN DiemThanhPhan d ON d.TieuChiId = t.TieuChiId
                WHERE b.LopHocPhanId = @l
                GROUP BY d.SinhVienId, b.BaiKiemTraId", new SqlParameter("@l", lopHocPhanId.Value));

            // Thống kê đạt từng CLO của lớp
            ViewBag.ThongKeCLO = DbHelper.Sql(@"
                SELECT c.MaCLO, c.MoTa, c.NguongDatPhanTram,
                       ISNULL(kq.TongSV, 0) AS TongSV, ISNULL(kq.SoSVDat, 0) AS SoSVDat,
                       CAST(ROUND(ISNULL(kq.TyLeDat, 0), 1) AS DECIMAL(5,1)) AS TyLeDat,
                       ISNULL(kq.KetLuan, N'Chưa đánh giá') AS KetLuan
                FROM LopHocPhan l
                JOIN CLO c ON c.HocPhanId = l.HocPhanId
                LEFT JOIN v_ThongKeCLO_LopHP kq ON kq.CLOId = c.CLOId AND kq.LopHocPhanId = l.LopHocPhanId
                WHERE l.LopHocPhanId = @l
                ORDER BY c.MaCLO", new SqlParameter("@l", lopHocPhanId.Value));
            return View();
        }

        // POST: CNHP tổng hợp điểm các lớp của học phần trong một học kỳ và gửi TBM (lớp 1 → 2)
        [HttpPost, ValidateAntiForgeryToken]
        public ActionResult TongHop(int hocPhanId, int hocKyId, string ghiChu)
        {
            try
            {
                var dt = DbHelper.Proc("sp_CNHP_TongHopVaGuiTBM",
                    new SqlParameter("@HocPhanId", hocPhanId), new SqlParameter("@HocKyId", hocKyId),
                    new SqlParameter("@NguoiDungId", NguoiDungIdHienTai),
                    new SqlParameter("@GhiChu", string.IsNullOrWhiteSpace(ghiChu) ? (object)DBNull.Value : ghiChu.Trim()));
                TempData["ThongBao"] = "Đã tổng hợp và gửi TBM duyệt " + dt.Rows[0]["SoLopDaGui"] + " lớp.";
            }
            catch (Exception ex) { TempData["Loi"] = ex.Message; }
            return RedirectToAction("ChiTiet", new { hocPhanId });
        }

        // POST: CNHP đồng ý (lớp về 0) hoặc từ chối yêu cầu GV xin mở lại nhập điểm
        [HttpPost, ValidateAntiForgeryToken]
        public ActionResult DuyetMoLai(int lopHocPhanId, int hocPhanId, bool dongY, string lyDoTuChoi)
        {
            try
            {
                DbHelper.Proc("sp_CNHP_DuyetYeuCauMoLaiNhapDiem",
                    new SqlParameter("@LopHocPhanId", lopHocPhanId), new SqlParameter("@NguoiDungId", NguoiDungIdHienTai),
                    new SqlParameter("@DongY", dongY),
                    new SqlParameter("@LyDoTuChoi", string.IsNullOrWhiteSpace(lyDoTuChoi) ? (object)DBNull.Value : lyDoTuChoi.Trim()));
                TempData["ThongBao"] = dongY ? "Đã mở lại nhập điểm cho lớp, GV có thể sửa và chốt lại." : "Đã từ chối yêu cầu mở lại.";
            }
            catch (Exception ex) { TempData["Loi"] = ex.Message; }
            return RedirectToAction("ChiTiet", new { hocPhanId });
        }

        private static DataTable LocTheoHocPhan(DataTable dt, string maHocPhan)
        {
            var kq = dt.Clone();
            foreach (DataRow r in dt.Rows)
                if (Convert.ToString(r["MaHocPhan"]) == maHocPhan) kq.ImportRow(r);
            return kq;
        }

        public static string TenTrangThai(int tt)
        {
            switch (tt)
            {
                case 0: return "GV đang nhập điểm";
                case 1: return "GV đã chốt, chờ CNHP tổng hợp";
                case 2: return "CNHP đã gửi, chờ TBM duyệt";
                case 3: return "TBM đã duyệt, chờ BCN công bố";
                case 4: return "Đã công bố";
                default: return "Không rõ";
            }
        }
    }
}
