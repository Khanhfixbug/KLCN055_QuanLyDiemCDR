using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using KLCN055_QuanLyDiemCDR.Areas.SinhVien.Data.DTOs;
using KLCN055_QuanLyDiemCDR.Repositories;

namespace KLCN055_QuanLyDiemCDR.Areas.SinhVien.Data.Repositories
{
    public interface ISinhVienRepository
    {
        int? LaySinhVienIdTheoNguoiDung(int nguoiDungId);
        SVThongTinDTO LayThongTin(int sinhVienId);
        List<SVLopHocPhanDTO> LayDanhSachLop(int sinhVienId);
        SVBangDiemDTO LayBangDiem(int sinhVienId, int lopHocPhanId);
        List<SVBaiDiemDTO> LayDiemTheoBai(int sinhVienId, int lopHocPhanId);
        List<SVCLODTO> LayKetQuaCLO(int sinhVienId, int lopHocPhanId);
    }

    public class SinhVienRepository : BaseRepository, ISinhVienRepository
    {
        /* Điểm chữ thang 10 chuẩn tín chỉ */
        private static string ChuTuHe10(decimal? d)
        {
            if (!d.HasValue) return null;
            if (d.Value >= 8.5m) return "A";
            if (d.Value >= 7.0m) return "B";
            if (d.Value >= 5.5m) return "C";
            if (d.Value >= 4.0m) return "D";
            return "F";
        }

        public int? LaySinhVienIdTheoNguoiDung(int nguoiDungId)
        {
            using (var conn = MoKetNoi())
            using (var cmd = new SqlCommand(
                "SELECT SinhVienId FROM SinhVien WHERE NguoiDungId = @nd", conn))
            {
                cmd.Parameters.AddWithValue("@nd", nguoiDungId);
                var o = cmd.ExecuteScalar();
                return (o == null || o == DBNull.Value) ? (int?)null : Convert.ToInt32(o);
            }
        }

        public SVThongTinDTO LayThongTin(int sinhVienId)
        {
            using (var conn = MoKetNoi())
            using (var cmd = new SqlCommand(
                @"SELECT sv.SinhVienId, sv.MaSV,
                         (ISNULL(sv.HoLot + ' ', '') + ISNULL(sv.Ten, '')) AS HoTen,
                         sv.Lop, nd.Email
                  FROM SinhVien sv JOIN NguoiDung nd ON nd.NguoiDungId = sv.NguoiDungId
                  WHERE sv.SinhVienId = @sv", conn))
            {
                cmd.Parameters.AddWithValue("@sv", sinhVienId);
                using (var r = cmd.ExecuteReader())
                    return r.Read() ? new SVThongTinDTO
                    {
                        SinhVienId = r.GetInt32(0),
                        MaSV = r.GetString(1),
                        HoTen = r.IsDBNull(2) ? "" : r.GetString(2),
                        LopSinhHoat = r.IsDBNull(3) ? "" : r.GetString(3),
                        Email = r.IsDBNull(4) ? "" : r.GetString(4)
                    } : null;
            }
        }

        public List<SVLopHocPhanDTO> LayDanhSachLop(int sinhVienId)
        {
            var ds = new List<SVLopHocPhanDTO>();
            using (var conn = MoKetNoi())
            using (var cmd = new SqlCommand(
                @"SELECT lhp.LopHocPhanId, lhp.MaLopHP, hp.MaHocPhan, hp.TenMonHoc, hp.SoTinChi,
                         hk.HocKy, hk.NamHoc, lhp.TrangThaiDuyetDiem,
                         g.DiemGPATongKet, k.KetQuaDatCDR
                  FROM DangKyHocPhan dk
                  JOIN LopHocPhan lhp    ON lhp.LopHocPhanId = dk.LopHocPhanId
                  JOIN HocPhan hp        ON hp.HocPhanId     = lhp.HocPhanId
                  JOIN DanhMucHocKy hk   ON hk.HocKyId       = lhp.HocKyId
                  LEFT JOIN DiemGPA g          ON g.SinhVienId = dk.SinhVienId AND g.LopHocPhanId = lhp.LopHocPhanId
                  LEFT JOIN KetQuaCDRHocPhan k ON k.SinhVienId = dk.SinhVienId AND k.LopHocPhanId = lhp.LopHocPhanId
                  WHERE dk.SinhVienId = @sv
                  ORDER BY hk.NamHoc DESC, hk.HocKy DESC, hp.MaHocPhan", conn))
            {
                cmd.Parameters.AddWithValue("@sv", sinhVienId);
                using (var r = cmd.ExecuteReader())
                    while (r.Read())
                        ds.Add(new SVLopHocPhanDTO
                        {
                            LopHocPhanId = r.GetInt32(0),
                            MaLopHP = r.GetString(1),
                            MaHocPhan = r.GetString(2),
                            TenMonHoc = r.GetString(3),
                            SoTinChi = r.GetInt32(4),
                            HocKyNamHoc = $"HK{r.GetInt32(5)} – {r.GetString(6)}",
                            TrangThaiDuyetDiem = r.GetInt32(7),
                            DiemGPATongKet = r.IsDBNull(8) ? (decimal?)null : r.GetDecimal(8),
                            KetQuaDatCDR = r.IsDBNull(9) ? "" : r.GetString(9)
                        });
            }
            return ds;
        }

        /* =========================================================
           ✅ BẢNG ĐIỂM — BẢN ĐÃ SỬA NGOẶC KHỐM
           Bỏ 3 cột cũ; đọc DiemQuaTrinh / DiemCuoiKy / DiemGPATongKet;
           điểm chữ tính trong C#; SV không đăng ký lớp → trả null
           ========================================================= */
        public SVBangDiemDTO LayBangDiem(int sinhVienId, int lopHocPhanId)
        {
            using (var conn = MoKetNoi())
            using (var cmd = new SqlCommand(
                @"SELECT lhp.LopHocPhanId, lhp.MaLopHP, hp.MaHocPhan, hp.TenMonHoc, hp.SoTinChi,
                         hk.HocKy, hk.NamHoc, lhp.NgayCongBo,
                         g.DiemQuaTrinh, g.DiemCuoiKy, g.DiemGPATongKet,
                         k.GPATichLuy, k.KetQuaDatCDR
                  FROM DangKyHocPhan dk
                  JOIN LopHocPhan lhp  ON lhp.LopHocPhanId = dk.LopHocPhanId
                  JOIN HocPhan hp      ON hp.HocPhanId     = lhp.HocPhanId
                  JOIN DanhMucHocKy hk ON hk.HocKyId       = lhp.HocKyId
                  LEFT JOIN DiemGPA g          ON g.SinhVienId = dk.SinhVienId AND g.LopHocPhanId = lhp.LopHocPhanId
                  LEFT JOIN KetQuaCDRHocPhan k ON k.SinhVienId = dk.SinhVienId AND k.LopHocPhanId = lhp.LopHocPhanId
                  WHERE dk.SinhVienId = @sv AND lhp.LopHocPhanId = @lop", conn))
            {
                cmd.Parameters.AddWithValue("@sv", sinhVienId);
                cmd.Parameters.AddWithValue("@lop", lopHocPhanId);

                using (var r = cmd.ExecuteReader())
                {                                   // ✅ MỞ NGOẶC — toàn bộ phần đọc nằm TRONG scope của r
                    if (!r.Read()) return null;     // SV không đăng ký lớp này

                    decimal? tong = r.IsDBNull(10) ? (decimal?)null : r.GetDecimal(10);

                    return new SVBangDiemDTO
                    {
                        LopHocPhanId = r.GetInt32(0),
                        MaLopHP = r.GetString(1),
                        MaHocPhan = r.GetString(2),
                        TenMonHoc = r.GetString(3),
                        SoTinChi = r.GetInt32(4),
                        HocKyNamHoc = $"HK{r.GetInt32(5)} – {r.GetString(6)}",
                        NgayCongBo = r.IsDBNull(7) ? (DateTime?)null : r.GetDateTime(7),
                        DiemQuaTrinh = r.IsDBNull(8) ? (decimal?)null : r.GetDecimal(8),
                        DiemCuoiKy = r.IsDBNull(9) ? (decimal?)null : r.GetDecimal(9),
                        DiemGPATongKet = tong,
                        DiemChu = ChuTuHe10(tong),
                        GPATichLuy = r.IsDBNull(11) ? (decimal?)null : r.GetDecimal(11),
                        KetQuaDatCDR = r.IsDBNull(12) ? "" : r.GetString(12)
                    };
                }                                   // ✅ ĐÓNG NGOẶC
            }
        }

        public List<SVBaiDiemDTO> LayDiemTheoBai(int sinhVienId, int lopHocPhanId)
        {
            var ds = new List<SVBaiDiemDTO>();
            using (var conn = MoKetNoi())
            using (var cmd = new SqlCommand(
                @"SELECT b.BaiKiemTraId, b.TenBaiKiemTra, b.LoaiBaiKiemTra, b.TiLePhanTram,
                         SUM(d.DiemDat)   AS DiemDat,
                         SUM(t.DiemToiDa) AS DiemToiDa,
                         CASE WHEN SUM(t.DiemToiDa) > 0
                              THEN ROUND(SUM(d.DiemDat) / SUM(t.DiemToiDa) * 10, 2) ELSE NULL END AS DiemHe10
                  FROM BaiKiemTra b
                  JOIN TieuChiChamDiem t ON t.BaiKiemTraId = b.BaiKiemTraId
                  LEFT JOIN DiemThanhPhan d ON d.TieuChiId = t.TieuChiId AND d.SinhVienId = @sv
                  WHERE b.LopHocPhanId = @lop
                  GROUP BY b.BaiKiemTraId, b.TenBaiKiemTra, b.LoaiBaiKiemTra, b.TiLePhanTram, b.ThuTu
                  ORDER BY b.ThuTu, b.BaiKiemTraId", conn))
            {
                cmd.Parameters.AddWithValue("@sv", sinhVienId);
                cmd.Parameters.AddWithValue("@lop", lopHocPhanId);
                using (var r = cmd.ExecuteReader())
                    while (r.Read())
                        ds.Add(new SVBaiDiemDTO
                        {
                            BaiKiemTraId = r.GetInt32(0),
                            TenBaiKiemTra = r.IsDBNull(1) ? "" : r.GetString(1),
                            LoaiBaiKiemTra = r.IsDBNull(2) ? "" : r.GetString(2),
                            TyLePhanTram = r.IsDBNull(3) ? 0m : r.GetDecimal(3),
                            DiemDat = r.IsDBNull(4) ? (decimal?)null : r.GetDecimal(4),
                            DiemToiDa = r.IsDBNull(5) ? (decimal?)null : r.GetDecimal(5),
                            DiemHe10 = r.IsDBNull(6) ? (decimal?)null : r.GetDecimal(6)
                        });
            }
            return ds;
        }

        public List<SVCLODTO> LayKetQuaCLO(int sinhVienId, int lopHocPhanId)
        {
            var ds = new List<SVCLODTO>();
            using (var conn = MoKetNoi())
            using (var cmd = new SqlCommand(
                @"SELECT c.CLOId, c.MaCLO, c.MoTa, c.NguongDatPhanTram,
                         x.DiemTB_CLO_He10,
                         CASE WHEN x.DiemTB_CLO_He10 >= c.NguongDatPhanTram / 10.0 THEN 1 ELSE 0 END AS Dat
                  FROM v_TB_CLO_SinhVien x
                  JOIN CLO c ON c.CLOId = x.CLOId
                  WHERE x.SinhVienId = @sv AND x.LopHocPhanId = @lop
                  ORDER BY c.MaCLO", conn))
            {
                cmd.Parameters.AddWithValue("@sv", sinhVienId);
                cmd.Parameters.AddWithValue("@lop", lopHocPhanId);
                using (var r = cmd.ExecuteReader())
                    while (r.Read())
                        ds.Add(new SVCLODTO
                        {
                            CLOId = r.GetInt32(0),
                            MaCLO = r.GetString(1),
                            MoTa = r.IsDBNull(2) ? "" : r.GetString(2),
                            NguongDatPhanTram = r.GetInt32(3),
                            DiemTBHe10 = r.IsDBNull(4) ? (decimal?)null : r.GetDecimal(4),
                            Dat = r.GetInt32(5) == 1
                        });
            }
            return ds;
        }
    }
}