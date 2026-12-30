using KLCN055_QuanLyDiemCDR.Areas.CNHP.Data.DTOs;
using KLCN055_QuanLyDiemCDR.Repositories;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;

namespace KLCN055_QuanLyDiemCDR.Areas.CNHP.Data.Repositories
{
    public interface ILopHocPhanRepository
    {
        LopHocPhanDTO LayTheoId(int lopHocPhanId);
        void CloneTemplate(int lopHocPhanId);
        void KhoaCauTruc(int lopHocPhanId, int nguoiDungId);
        void GuiLenTBM(int lopHocPhanId, int nguoiDungId, string ghiChu);
        void MoLaiChinhSua(int lopHocPhanId, int nguoiDungId);
        List<LichSuDuyetCauTrucDTO> LayLichSuDuyet(int lopHocPhanId);
        bool LaNguoiDuocPhepLop(int lopHocPhanId, int nguoiDungId);
    }

    public class LopHocPhanRepository : BaseRepository, ILopHocPhanRepository
    {
        public LopHocPhanDTO LayTheoId(int lopHocPhanId)
        {
            using (var conn = MoKetNoi())
            using (var cmd = new SqlCommand(
                @"SELECT l.LopHocPhanId, l.MaLopHP, l.HocPhanId, hp.TenMonHoc,
                         l.TrangThaiCauTrucDiem, l.GhiChuTuChoi, l.PhienBanCauTruc,
                         hk.HocKy, hk.NamHoc,
                         (SELECT COUNT(*) FROM DangKyHocPhan dk
                           WHERE dk.LopHocPhanId = l.LopHocPhanId) AS SiSo,
                         l.NguoiGuiDuyetId, l.NgayGuiDuyet,
                         l.NguoiDuyetId,    l.NgayDuyet,
                         ng1.HoTen AS TenNguoiGui,
                         ng2.HoTen AS TenNguoiDuyet
                  FROM LopHocPhan l
                  JOIN HocPhan hp      ON hp.HocPhanId = l.HocPhanId
                  JOIN DanhMucHocKy hk ON hk.HocKyId   = l.HocKyId
                  LEFT JOIN NguoiDung ng1 ON ng1.NguoiDungId = l.NguoiGuiDuyetId
                  LEFT JOIN NguoiDung ng2 ON ng2.NguoiDungId = l.NguoiDuyetId
                  WHERE l.LopHocPhanId = @id", conn))
            {
                cmd.Parameters.AddWithValue("@id", lopHocPhanId);
                using (var r = cmd.ExecuteReader())
                    return r.Read() ? new LopHocPhanDTO
                    {
                        LopHocPhanId = r.GetInt32(0),
                        MaLopHP = r.GetString(1),
                        HocPhanId = r.GetInt32(2),
                        TenMonHoc = r.GetString(3),
                        TrangThaiCauTruc = r.IsDBNull(4) ? "Draft" : r.GetString(4),
                        GhiChuTuChoi = r.IsDBNull(5) ? "" : r.GetString(5),
                        PhienBanCauTruc = r.GetInt32(6),
                        HocKyNamHoc = $"HK{r.GetInt32(7)} – {r.GetString(8)}",
                        SiSo = r.GetInt32(9),
                        NguoiGuiDuyetId = r.IsDBNull(10) ? (int?)null : r.GetInt32(10),
                        NgayGuiDuyet = r.IsDBNull(11) ? (DateTime?)null : r.GetDateTime(11),
                        NguoiDuyetId = r.IsDBNull(12) ? (int?)null : r.GetInt32(12),
                        NgayDuyet = r.IsDBNull(13) ? (DateTime?)null : r.GetDateTime(13),
                        TenNguoiGui = r.IsDBNull(14) ? "" : r.GetString(14),
                        TenNguoiDuyet = r.IsDBNull(15) ? "" : r.GetString(15)
                    } : null;
            }
        }

        public void CloneTemplate(int lopHocPhanId)
        {
            using (var conn = MoKetNoi())
            using (var cmd = new SqlCommand("sp_CloneTemplateVaoLop", conn))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@LopHocPhanId", lopHocPhanId);
                try { cmd.ExecuteNonQuery(); }
                catch (SqlException ex) { throw new BusinessException(ex.Message); }
            }
        }

        public void KhoaCauTruc(int lopHocPhanId, int nguoiDungId)
        {
            using (var conn = MoKetNoi())
            using (var cmd = new SqlCommand("sp_KhoaCauTrucDiem", conn))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@LopHocPhanId", lopHocPhanId);
                cmd.Parameters.AddWithValue("@NguoiDungId", nguoiDungId);
                try { cmd.ExecuteNonQuery(); }
                catch (SqlException ex) { throw new BusinessException(ex.Message); }
            }
        }

        public void GuiLenTBM(int lopHocPhanId, int nguoiDungId, string ghiChu)
        {
            using (var conn = MoKetNoi())
            using (var cmd = new SqlCommand("sp_CNHP_GuiCauTrucLenTBM", conn))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@LopHocPhanId", lopHocPhanId);
                cmd.Parameters.AddWithValue("@NguoiDungId", nguoiDungId);
                cmd.Parameters.AddWithValue("@GhiChu", (object)ghiChu ?? DBNull.Value);
                try { cmd.ExecuteNonQuery(); }
                catch (SqlException ex) { throw new BusinessException(ex.Message); }
            }
        }

        public void MoLaiChinhSua(int lopHocPhanId, int nguoiDungId)
        {
            using (var conn = MoKetNoi())
            using (var cmd = new SqlCommand("sp_CNHP_MoLaiChinhSua", conn))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@LopHocPhanId", lopHocPhanId);
                cmd.Parameters.AddWithValue("@NguoiDungId", nguoiDungId);
                try { cmd.ExecuteNonQuery(); }
                catch (SqlException ex) { throw new BusinessException(ex.Message); }
            }
        }

        public List<LichSuDuyetCauTrucDTO> LayLichSuDuyet(int lopHocPhanId)
        {
            var ds = new List<LichSuDuyetCauTrucDTO>();
            using (var conn = MoKetNoi())
            using (var cmd = new SqlCommand(
                @"SELECT ls.LichSuId, ls.HanhDong, nd.HoTen, ls.GhiChu, ls.NgayThucHien
                  FROM LichSuDuyetCauTruc ls
                  JOIN NguoiDung nd ON nd.NguoiDungId = ls.NguoiDungId
                  WHERE ls.LopHocPhanId = @id
                  ORDER BY ls.NgayThucHien", conn))
            {
                cmd.Parameters.AddWithValue("@id", lopHocPhanId);
                using (var r = cmd.ExecuteReader())
                    while (r.Read())
                        ds.Add(new LichSuDuyetCauTrucDTO
                        {
                            LichSuId = r.GetInt32(0),
                            HanhDong = r.GetString(1),
                            TenNguoi = r.GetString(2),
                            GhiChu = r.IsDBNull(3) ? "" : r.GetString(3),
                            NgayThucHien = r.GetDateTime(4)
                        });
            }
            return ds;
        }

        public bool LaNguoiDuocPhepLop(int lopHocPhanId, int nguoiDungId)
        {
            using (var conn = MoKetNoi())
            using (var cmd = new SqlCommand(
                @"SELECT CASE
                    WHEN EXISTS (SELECT 1 FROM NguoiDung nd JOIN VaiTro vt ON vt.VaiTroId = nd.VaiTroId
                                 WHERE nd.NguoiDungId = @nd AND vt.TenVaiTro = 'Admin') THEN 1
                    WHEN EXISTS (SELECT 1 FROM PhanCongGiangDay pc JOIN GiangVien gv ON gv.GiangVienId = pc.GiangVienId
                                 WHERE gv.NguoiDungId = @nd AND pc.LopHocPhanId = @lop) THEN 1
                    WHEN EXISTS (SELECT 1 FROM LopHocPhan l
                                 JOIN HocPhan hp   ON hp.HocPhanId = l.HocPhanId
                                 JOIN GiangVien gv ON gv.GiangVienId = hp.GiangVienChuNhiemId
                                 WHERE l.LopHocPhanId = @lop AND gv.NguoiDungId = @nd) THEN 1
                    ELSE 0 END", conn))
            {
                cmd.Parameters.AddWithValue("@nd", nguoiDungId);
                cmd.Parameters.AddWithValue("@lop", lopHocPhanId);
                return (int)cmd.ExecuteScalar() == 1;
            }
        }
    }
}