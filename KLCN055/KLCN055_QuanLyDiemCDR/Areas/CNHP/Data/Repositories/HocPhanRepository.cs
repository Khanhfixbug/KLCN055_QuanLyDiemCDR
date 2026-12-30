using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using KLCN055_QuanLyDiemCDR.Areas.CNHP.Data.DTOs;
using KLCN055_QuanLyDiemCDR.Repositories;

namespace KLCN055_QuanLyDiemCDR.Areas.CNHP.Data.Repositories
{
    public interface IHocPhanRepository
    {
        List<HocPhanDTO> LayDanhSach(string tuKhoa, int? locCNHP = null);
        HocPhanDTO LayTheoId(int hocPhanId);
        List<PhanCongLopDTO> LayLopHocPhan(int hocPhanId, int? hocKyId);
        void CapNhat(HocPhanDTO dto);
        bool LaCNHPCuaMon(int hocPhanId, int nguoiDungId);
    }

    public class HocPhanRepository : BaseRepository, IHocPhanRepository
    {
        /* =========================================================
           SQL NỀN — CNHP thuộc MÔN:
           HocPhan.GiangVienChuNhiemId → GiangVien → NguoiDung.HoTen
           (KHÔNG còn đọc PhanCongGiangDay.LaChuNhiemHocPhan)
           Thứ tự cột giữ nguyên 0→12 để Map() không đổi chỉ số
           ========================================================= */
        private const string SQL_HP =
            @"SELECT hp.HocPhanId, hp.CTDTId, hp.MaHocPhan, hp.MaTuQuan, hp.TenMonHoc,
                     hp.KhoiKienThuc, hp.SoTinChi, hp.LoaiHP, hp.LaHocPhanCotLoi, hp.ThuTu,
                     hp.KhoaQuanLyMonHocId, k.TenKhoa AS TenKhoaQuanLy,
                     cn.HoTen AS TenChuNhiem
              FROM HocPhan hp
              LEFT JOIN Khoa k       ON k.KhoaId       = hp.KhoaQuanLyMonHocId
              LEFT JOIN GiangVien gv ON gv.GiangVienId = hp.GiangVienChuNhiemId
              LEFT JOIN NguoiDung cn ON cn.NguoiDungId = gv.NguoiDungId ";

        /* ---------- Danh sách môn + tìm kiếm + lọc "môn tôi làm CNHP" ---------- */
        public List<HocPhanDTO> LayDanhSach(string tuKhoa, int? locCNHP = null)
        {
            var ds = new List<HocPhanDTO>();
            using (var conn = MoKetNoi())
            using (var cmd = new SqlCommand(SQL_HP +
                "WHERE (@tk IS NULL OR hp.TenMonHoc LIKE CONCAT('%', @tk, '%') " +
                "       OR hp.MaHocPhan LIKE CONCAT('%', @tk, '%')) " +
                "  AND (@loc IS NULL OR hp.GiangVienChuNhiemId = " +
                "          (SELECT g2.GiangVienId FROM GiangVien g2 WHERE g2.NguoiDungId = @loc)) " +
                "ORDER BY hp.ThuTu, hp.MaHocPhan", conn))
            {
                cmd.Parameters.AddWithValue("@tk", (object)tuKhoa ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@loc", (object)locCNHP ?? DBNull.Value);
                using (var r = cmd.ExecuteReader())
                    while (r.Read()) ds.Add(Map(r));
            }
            return ds;
        }

        /* ---------- Chi tiết 1 môn ---------- */
        public HocPhanDTO LayTheoId(int hocPhanId)
        {
            using (var conn = MoKetNoi())
            using (var cmd = new SqlCommand(SQL_HP + "WHERE hp.HocPhanId = @id", conn))
            {
                cmd.Parameters.AddWithValue("@id", hocPhanId);
                using (var r = cmd.ExecuteReader())
                    return r.Read() ? Map(r) : null;
            }
        }

        /* ---------- Danh sách lớp của môn (GV giảng dạy + CNHP của môn) ---------- */
        public List<PhanCongLopDTO> LayLopHocPhan(int hocPhanId, int? hocKyId)
        {
            var ds = new List<PhanCongLopDTO>();
            using (var conn = MoKetNoi())
            using (var cmd = new SqlCommand(
                @"SELECT lhp.LopHocPhanId, lhp.MaLopHP, lhp.Phong,
                         hk.HocKy, hk.NamHoc,
                         (SELECT COUNT(*) FROM DangKyHocPhan dk
                           WHERE dk.LopHocPhanId = lhp.LopHocPhanId) AS SiSo,
                         STRING_AGG(nd.HoTen, ', ') AS TenGiangVien,
                         (SELECT cn2.HoTen
                           FROM HocPhan hp2
                           LEFT JOIN GiangVien gvcn ON gvcn.GiangVienId = hp2.GiangVienChuNhiemId
                           LEFT JOIN NguoiDung cn2  ON cn2.NguoiDungId = gvcn.NguoiDungId
                           WHERE hp2.HocPhanId = lhp.HocPhanId) AS TenChuNhiem,
                         lhp.TrangThaiCauTrucDiem
                  FROM LopHocPhan lhp
                  JOIN DanhMucHocKy hk        ON hk.HocKyId      = lhp.HocKyId
                  LEFT JOIN PhanCongGiangDay pc ON pc.LopHocPhanId = lhp.LopHocPhanId
                  LEFT JOIN GiangVien gv        ON gv.GiangVienId  = pc.GiangVienId
                  LEFT JOIN NguoiDung nd        ON nd.NguoiDungId  = gv.NguoiDungId
                  WHERE lhp.HocPhanId = @hp AND (@hk IS NULL OR lhp.HocKyId = @hk)
                  GROUP BY lhp.LopHocPhanId, lhp.MaLopHP, lhp.Phong,
                           hk.HocKy, hk.NamHoc, lhp.TrangThaiCauTrucDiem, lhp.HocPhanId
                  ORDER BY lhp.MaLopHP", conn))
            {
                cmd.Parameters.AddWithValue("@hp", hocPhanId);
                cmd.Parameters.AddWithValue("@hk", (object)hocKyId ?? DBNull.Value);
                using (var r = cmd.ExecuteReader())
                    while (r.Read())
                        ds.Add(new PhanCongLopDTO
                        {
                            LopHocPhanId = r.GetInt32(0),
                            MaLopHP = r.GetString(1),
                            Phong = r.IsDBNull(2) ? "" : r.GetString(2),
                            HocKyNamHoc = $"HK{r.GetInt32(3)} – {r.GetString(4)}",
                            SiSo = r.GetInt32(5),
                            TenGiangVien = r.IsDBNull(6) ? "(chưa phân công)" : r.GetString(6),
                            TenChuNhiem = r.IsDBNull(7) ? "" : r.GetString(7),
                            TrangThaiCauTruc = r.IsDBNull(8) ? "Draft" : r.GetString(8)
                        });
            }
            return ds;
        }

        /* ---------- Cập nhật thông tin môn (không đụng CNHP — CNHP do TBM gán bằng SP riêng) ---------- */
        public void CapNhat(HocPhanDTO dto)
        {
            using (var conn = MoKetNoi())
            using (var cmd = new SqlCommand(
                @"UPDATE HocPhan
                  SET MaTuQuan = @mtq, TenMonHoc = @ten, KhoiKienThuc = @kk,
                      SoTinChi = @stc, LoaiHP = @loai, LaHocPhanCotLoi = @cotloi,
                      ThuTu = @tt, KhoaQuanLyMonHocId = @khoa
                  WHERE HocPhanId = @id", conn))
            {
                cmd.Parameters.AddWithValue("@mtq", (object)dto.MaTuQuan ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@ten", dto.TenMonHoc);
                cmd.Parameters.AddWithValue("@kk", (object)dto.KhoiKienThuc ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@stc", dto.SoTinChi);
                cmd.Parameters.AddWithValue("@loai", (object)dto.LoaiHP ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@cotloi", dto.LaHocPhanCotLoi);
                cmd.Parameters.AddWithValue("@tt", dto.ThuTu);
                cmd.Parameters.AddWithValue("@khoa", (object)dto.KhoaQuanLyMonHocId ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@id", dto.HocPhanId);
                try { cmd.ExecuteNonQuery(); }
                catch (SqlException ex) when (ex.Number == 547)
                {
                    throw new BusinessException(
                        "Cập nhật thất bại: tổng tín chỉ LT+TH không khớp tổng tín chỉ (CK_HocPhan_TinChiLT_TH), " +
                        "hoặc khoa quản lý không hợp lệ.");
                }
            }
        }

        /* =========================================================
           NGƯỜI NÀY CÓ PHẢI CNHP CỦA MÔN? (Admin luôn đúng)
           ========================================================= */
        public bool LaCNHPCuaMon(int hocPhanId, int nguoiDungId)
        {
            using (var conn = MoKetNoi())
            using (var cmd = new SqlCommand(
                @"SELECT CASE
                    WHEN EXISTS (SELECT 1 FROM NguoiDung nd JOIN VaiTro vt ON vt.VaiTroId = nd.VaiTroId
                                 WHERE nd.NguoiDungId = @nd AND vt.TenVaiTro = 'Admin') THEN 1
                    WHEN EXISTS (SELECT 1 FROM HocPhan hp
                                 JOIN GiangVien gv ON gv.GiangVienId = hp.GiangVienChuNhiemId
                                 WHERE hp.HocPhanId = @hp AND gv.NguoiDungId = @nd) THEN 1
                    ELSE 0 END", conn))
            {
                cmd.Parameters.AddWithValue("@nd", nguoiDungId);
                cmd.Parameters.AddWithValue("@hp", hocPhanId);
                return (int)cmd.ExecuteScalar() == 1;
            }
        }

        private static HocPhanDTO Map(IDataRecord r) => new HocPhanDTO
        {
            HocPhanId = r.GetInt32(0),
            CTDTId = r.GetInt32(1),
            MaHocPhan = r.GetString(2),
            MaTuQuan = r.IsDBNull(3) ? "" : r.GetString(3),
            TenMonHoc = r.GetString(4),
            KhoiKienThuc = r.IsDBNull(5) ? "" : r.GetString(5),
            SoTinChi = r.GetInt32(6),
            LoaiHP = r.IsDBNull(7) ? "" : r.GetString(7),
            LaHocPhanCotLoi = r.GetBoolean(8),
            ThuTu = r.IsDBNull(9) ? 0 : r.GetInt32(9),
            KhoaQuanLyMonHocId = r.IsDBNull(10) ? (int?)null : r.GetInt32(10),
            TenKhoaQuanLy = r.IsDBNull(11) ? "" : r.GetString(11),
            TenChuNhiem = r.IsDBNull(12) ? "" : r.GetString(12)
        };

        // Trong HocPhanRepository.cs
        public List<HocPhanDTO> LayMonKhacCungCTDT(int hocPhanId)
        {
            var ds = new List<HocPhanDTO>();
            using (var conn = MoKetNoi())
            using (var cmd = new SqlCommand(@"
        SELECT hp2.MaHocPhan, hp2.TenMonHoc
        FROM HocPhan hp1
        JOIN HocPhan hp2 ON hp2.CTDTId = hp1.CTDTId AND hp2.HocPhanId <> hp1.HocPhanId
        WHERE hp1.HocPhanId = @hp
        ORDER BY hp2.ThuTu", conn))
            {
                cmd.Parameters.AddWithValue("@hp", hocPhanId);
                using (var r = cmd.ExecuteReader())
                    while (r.Read())
                        ds.Add(new HocPhanDTO { MaHocPhan = r.GetString(0), TenMonHoc = r.GetString(1) });
            }
            return ds;
        }
    }
}