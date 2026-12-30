using KLCN055_QuanLyDiemCDR.Areas.GiangVien.Data.ViewModels;
using KLCN055_QuanLyDiemCDR.Repositories;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;

namespace KLCN055_QuanLyDiemCDR.Areas.GiangVien.Data.Repositories
{
    public class GiangVienDeCuongRepository : BaseRepository
    {
        /* =========================================================
           ✅ WHITELIST DUY NHẤT: GV chỉ được xem/tải đề cương
           khi BCN Khoa đã PHÊ DUYỆT CHÍNH THỨC.
           Các mốc trước đó (DaDuyet / ChoDuyetBCN) là nội bộ
           giữa CNHP ↔ TBM ↔ BCN, GV chưa được tiếp cận.
           ========================================================= */
        private static readonly HashSet<string> TT_TAI_DUOC = new HashSet<string>(StringComparer.OrdinalIgnoreCase)
        {
            "ChinhThuc"    // BCN đã phê duyệt chính thức — ÁP DỤNG
        };

        /* Môn tôi tham gia: dạy lớp HOẶC được gán vào đề cương */
        public List<GvMonVM> DanhSachMonToiThamGia(int nguoiDungId)
        {
            var ds = new List<GvMonVM>();
            using (var conn = MoKetNoi())
            using (var cmd = new SqlCommand(@"
                SELECT DISTINCT hp.HocPhanId, hp.MaHocPhan, hp.TenMonHoc,
                       dc.DeCuongId, dc.TrangThai, dc.NgayDuyet, dc.LanPheDuyet
                FROM HocPhan hp
                LEFT JOIN DeCuongHocPhan dc ON dc.HocPhanId = hp.HocPhanId
                WHERE EXISTS (SELECT 1 FROM PhanCongGiangDay pc
                              JOIN GiangVien gv ON gv.GiangVienId = pc.GiangVienId
                              JOIN LopHocPhan l ON l.LopHocPhanId = pc.LopHocPhanId
                              WHERE l.HocPhanId = hp.HocPhanId AND gv.NguoiDungId = @nd)
                   OR EXISTS (SELECT 1 FROM DeCuong_GiangVien dg
                              JOIN GiangVien gv ON gv.GiangVienId = dg.GiangVienId
                              WHERE dg.DeCuongId = dc.DeCuongId AND gv.NguoiDungId = @nd)
                ORDER BY hp.MaHocPhan", conn))
            {
                cmd.Parameters.AddWithValue("@nd", nguoiDungId);
                using (var r = cmd.ExecuteReader())
                    while (r.Read())
                        ds.Add(new GvMonVM
                        {
                            HocPhanId = r.GetInt32(0),
                            MaHocPhan = r.IsDBNull(1) ? "" : r.GetString(1),
                            TenMonHoc = r.IsDBNull(2) ? "" : r.GetString(2),
                            DeCuongId = r.IsDBNull(3) ? (int?)null : r.GetInt32(3),
                            TrangThai = r.IsDBNull(4) ? "" : r.GetString(4),
                            NgayDuyet = r.IsDBNull(5) ? (DateTime?)null : r.GetDateTime(5),
                            LanPheDuyet = r.IsDBNull(6) ? (int?)null : r.GetInt32(6)
                        });
            }
            return ds;
        }

        /* =========================================================
           ✅ FIX: Chốt quyền + trạng thái trước khi tải Word
           MỚI: chỉ cho phép tải khi TrangThai = 'ChinhThuc'
           (BCN Khoa đã phê duyệt chính thức — bản áp dụng)
           ========================================================= */
        public int LayDeCuongIdDaDuyet(int hocPhanId, int nguoiDungId)
        {
            using (var conn = MoKetNoi())
            using (var cmd = new SqlCommand(@"
                IF dbo.ufn_DuocXemDeCuong(@nd, @hp) = 0
                    THROW 56001, N'Bạn không có quyền xem đề cương của học phần này.', 1;

                DECLARE @dc INT = (SELECT DeCuongId FROM DeCuongHocPhan WHERE HocPhanId = @hp);
                DECLARE @tt NVARCHAR(20) = (SELECT TrangThai FROM DeCuongHocPhan WHERE DeCuongId = @dc);

                IF @dc IS NULL OR @tt <> N'ChinhThuc'
                BEGIN
                    DECLARE @msg NVARCHAR(500) =
                        N'Đề cương chưa được BCN Khoa phê duyệt chính thức — chưa thể tải. '
                        + N'Trạng thái hiện tại: ' + ISNULL(@tt, N'(chưa có đề cương)');
                    THROW 56002, @msg, 1;
                END

                SELECT @dc;", conn))
            {
                cmd.Parameters.AddWithValue("@nd", nguoiDungId);
                cmd.Parameters.AddWithValue("@hp", hocPhanId);
                try { return Convert.ToInt32(cmd.ExecuteScalar()); }
                catch (SqlException ex) { throw new BusinessException(ex.Message); }
            }
        }

        /* ✅ Helper dùng chung: GV chỉ tải được khi BCN đã phê duyệt chính thức */
        public bool DuocTaiDeCuong(string trangThai)
            => !string.IsNullOrWhiteSpace(trangThai)
               && TT_TAI_DUOC.Contains(trangThai.Trim());

        /* =========================================================
           ✅ FIX: Lọc thông báo theo trạng thái thật của đề cương
           - Thông báo 'DeCuongDaDuyet' (TBM đã ký) chỉ hiển thị
             khi đề cương đã đạt 'ChinhThuc' (BCN đã phê duyệt)
           - Tránh GV thấy chuông "đã duyệt" khi bản còn chờ BCN
           ========================================================= */
        public List<ThongBaoVM> LayThongBaoChuaDoc(int nguoiDungId)
        {
            var ds = new List<ThongBaoVM>();
            using (var conn = MoKetNoi())
            using (var cmd = new SqlCommand("dbo.sp_ThongBao_CuaNguoiDung", conn))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@NguoiDungId", nguoiDungId);
                cmd.Parameters.AddWithValue("@ChiChuaDoc", 1);
                using (var r = cmd.ExecuteReader())
                    while (r.Read())
                    {
                        var loai = r.IsDBNull(1) ? "" : r.GetString(1);
                        var dcId = r.IsDBNull(5) ? (int?)null : r.GetInt32(5);

                        /* Chặn thông báo sớm:
                           - 'DeCuongDaDuyet'    → chỉ hiện khi đã ChinhThuc
                           - 'DeCuongChoDuyetBCN'→ ẩn với GV (chỉ TBM/BCN/Admin thấy) */
                        if ((loai == "DeCuongDaDuyet" || loai == "DeCuongChoDuyetBCN") && dcId != null)
                        {
                            var tt = LayTrangThaiDeCuong(dcId.Value);
                            if (!string.Equals(tt, "ChinhThuc", StringComparison.OrdinalIgnoreCase))
                                continue;   // bỏ qua thông báo này
                        }

                        ds.Add(new ThongBaoVM
                        {
                            ThongBaoId = r.GetInt32(0),
                            NoiDung = r.IsDBNull(2) ? "" : r.GetString(2),
                            NgayGui = r.GetDateTime(3),
                            DeCuongId = dcId
                        });
                    }
            }
            return ds;
        }

        private string LayTrangThaiDeCuong(int deCuongId)
        {
            using (var conn = MoKetNoi())
            using (var c = new SqlCommand("SELECT TrangThai FROM DeCuongHocPhan WHERE DeCuongId = @dc", conn))
            {
                c.Parameters.AddWithValue("@dc", deCuongId);
                return c.ExecuteScalar() as string ?? "";
            }
        }

        public int? MoThongBaoVaLayHocPhan(int thongBaoId, int nguoiDungId)
        {
            using (var conn = MoKetNoi())
            {
                using (var c1 = new SqlCommand("dbo.sp_ThongBao_DanhDaDoc", conn))
                {
                    c1.CommandType = CommandType.StoredProcedure;
                    c1.Parameters.AddWithValue("@ThongBaoId", thongBaoId);
                    c1.Parameters.AddWithValue("@NguoiDungId", nguoiDungId);
                    c1.ExecuteNonQuery();
                }
                using (var c2 = new SqlCommand(@"
                    SELECT dc.HocPhanId FROM ThongBaoNhacNho t
                    JOIN DeCuongHocPhan dc ON dc.DeCuongId = t.DeCuongId
                    WHERE t.ThongBaoId = @id AND t.NguoiDungId = @nd", conn))
                {
                    c2.Parameters.AddWithValue("@id", thongBaoId);
                    c2.Parameters.AddWithValue("@nd", nguoiDungId);
                    var v = c2.ExecuteScalar();
                    return v == null || v == DBNull.Value ? (int?)null : Convert.ToInt32(v);
                }
            }
        }
    }
}