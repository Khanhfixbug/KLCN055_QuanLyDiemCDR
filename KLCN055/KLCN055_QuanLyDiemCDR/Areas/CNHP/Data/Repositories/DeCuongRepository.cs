using KLCN055_QuanLyDiemCDR.Areas.CNHP.Data.DTOs;
using KLCN055_QuanLyDiemCDR.Repositories;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text.RegularExpressions;

namespace KLCN055_QuanLyDiemCDR.Areas.CNHP.Data.Repositories
{
    /* =========================================================
       ✅ MỚI: DTO cho kết quả kiểm tra phủ CLO
       (dùng bởi Service.GuiDuyet để chặn đề cương thiếu phủ)
       ========================================================= */
    public class PhuCLODTO
    {
        public int SoTieuChiKhongGanCLO { get; set; }
        public List<string> CLOKhongDuocDanhGia { get; set; } = new List<string>();
    }

    public interface IDeCuongRepository
    {
        DeCuongDTO LayTheoHocPhan(int hocPhanId);
        void Luu(DeCuongDTO dto, int nguoiDungId);
        void GuiDuyet(int deCuongId, int nguoiDungId, string ghiChu);
        void MoLaiChinhSua(int deCuongId, int nguoiDungId);
        List<LichSuDuyetDeCuongDTO> LayLichSuDuyet(int deCuongId);
        int LayHocPhanIdTheoDeCuong(int deCuongId);
        string LayTrangThai(int deCuongId);
        int LuuKhung(DeCuongDTO dto, int nguoiDungId);
        List<CLODTO> LuuCLO(int hocPhanId, List<CLODTO> list, int nguoiDungId);
        void LuuChuong(int hocPhanId, List<ChuongDTO> list, int nguoiDungId);
        void LuuPhuongPhap(int hocPhanId, List<PhuongPhapDTO> list, int nguoiDungId);
        void LuuTaiLieu(int hocPhanId, List<TaiLieuDTO> list, int nguoiDungId);
        string LayTrangThaiTheoHocPhan(int hocPhanId);

        Dictionary<string, int> LayMucDoPLO_TuMaTran(int hocPhanId);
        Dictionary<string, string> LayMucDoPLO_TuMaTranRaw(int hocPhanId);

        List<GiangVienGanDeCuongDTO> LayGiangVienCoTheGan(int hocPhanId);
        void GanGiangVienVaoDeCuong(int hocPhanId, List<int> giangVienIds, int nguoiDungId);
        List<GiangVienGanDeCuongDTO> TimKiemGiangVien(int hocPhanId, string tuKhoa);

        /* ✅ MỚI: thống kê phủ CLO để Service chặn trước khi gửi duyệt */
        PhuCLODTO KiemTraPhuCLO(int hocPhanId);
    }

    public class DeCuongRepository : BaseRepository, IDeCuongRepository
    {
        private static readonly Regex RegexMucDo = new Regex(@"^([CPAR])?(\d+)(?:\.(\d+))?$",
            RegexOptions.Compiled | RegexOptions.IgnoreCase);

        /* =====================================================
           1. ĐỌC ĐỀ CƯƠNG
           ===================================================== */
        public DeCuongDTO LayTheoHocPhan(int hocPhanId)
        {
            var dto = new DeCuongDTO { HocPhanId = hocPhanId };
            using (var conn = MoKetNoi())
            {
                using (var cmd = new SqlCommand(@"
                    SELECT dc.DeCuongId, dc.TenTiengAnh,
                           COALESCE(NULLIF(LTRIM(RTRIM(ISNULL(k.TenKhoa, N'') +
                               CASE WHEN bm.TenBoMon IS NOT NULL THEN N' – ' + bm.TenBoMon ELSE N'' END)), N''),
                                    dc.DonViPhuTrach) AS DonViPhuTrach,
                           dc.SoTietLyThuyet, dc.SoTietTH, dc.SoGioTuHoc,
                           dc.MoTaHocPhan, dc.HocPhanTienQuyet, dc.HocPhanHocTruoc, dc.HocPhanSongHanh,
                           dc.TrangThai, dc.NguoiLapId, dc.NguoiDuyetId, dc.NgayDuyet, dc.GhiChuTuChoi, dc.ApDungTuHocKy,
                           hp.TenMonHoc, hp.MaHocPhan, hp.SoTinChi, hp.SoTinChiLyThuyet, hp.SoTinChiThucHanh, dc.HinhThucGiangDay,
                           hp.MaTuQuan, hp.KhoiKienThuc, hp.LoaiHP
                    FROM DeCuongHocPhan dc
                    JOIN HocPhan hp ON hp.HocPhanId = dc.HocPhanId
                    LEFT JOIN Khoa  k  ON k.KhoaId  = hp.KhoaQuanLyMonHocId
                    LEFT JOIN BoMon bm ON bm.BoMonId = hp.BoMonId
                    WHERE dc.HocPhanId = @hp", conn))
                {
                    cmd.Parameters.AddWithValue("@hp", hocPhanId);
                    using (var r = cmd.ExecuteReader())
                        if (r.Read())
                        {
                            dto.DeCuongId = r.IsDBNull(0) ? 0 : r.GetInt32(0);
                            dto.TenTiengAnh = r.IsDBNull(1) ? "" : r.GetString(1);
                            dto.DonViPhuTrach = r.IsDBNull(2) ? "" : r.GetString(2);
                            dto.SoTietLyThuyet = r.IsDBNull(3) ? (int?)null : r.GetInt32(3);
                            dto.SoTietTH = r.IsDBNull(4) ? (int?)null : r.GetInt32(4);
                            dto.SoGioTuHoc = r.IsDBNull(5) ? (int?)null : r.GetInt32(5);
                            dto.MoTaHocPhan = r.IsDBNull(6) ? "" : r.GetString(6);
                            dto.HocPhanTienQuyet = r.IsDBNull(7) ? "" : r.GetString(7);
                            dto.HocPhanHocTruoc = r.IsDBNull(8) ? "" : r.GetString(8);
                            dto.HocPhanSongHanh = r.IsDBNull(9) ? "" : r.GetString(9);
                            dto.TrangThai = r.IsDBNull(10) ? "DuThao" : r.GetString(10);
                            dto.NguoiLapId = r.IsDBNull(11) ? (int?)null : r.GetInt32(11);
                            dto.NguoiDuyetId = r.IsDBNull(12) ? (int?)null : r.GetInt32(12);
                            dto.NgayDuyet = r.IsDBNull(13) ? (DateTime?)null : r.GetDateTime(13);
                            dto.GhiChuTuChoi = r.IsDBNull(14) ? "" : r.GetString(14);
                            dto.ApDungTuHocKy = r.IsDBNull(15) ? (int?)null : r.GetInt32(15);
                            dto.TenHocPhan = r.IsDBNull(16) ? "" : r.GetString(16);
                            dto.MaHocPhan = r.IsDBNull(17) ? "" : r.GetString(17);
                            dto.SoTinChi = r.IsDBNull(18) ? (int?)null : r.GetInt32(18);
                            dto.SoTinChiLyThuyet = r.IsDBNull(19) ? (int?)null : r.GetInt32(19);
                            dto.SoTinChiThucHanh = r.IsDBNull(20) ? (int?)null : r.GetInt32(20);
                            dto.HinhThucGiangDay = r.IsDBNull(21) ? "" : r.GetString(21);
                            // Thông tin chung do BCN Khoa nhập ở CTĐT (chỉ hiển thị)
                            dto.MaTuQuan = r.IsDBNull(22) ? "" : Convert.ToString(r.GetValue(22));
                            dto.KhoiKienThuc = r.IsDBNull(23) ? "" : Convert.ToString(r.GetValue(23));
                            dto.LoaiHP = r.IsDBNull(24) ? "" : Convert.ToString(r.GetValue(24));
                        }
                }

                if (string.IsNullOrWhiteSpace(dto.TenHocPhan))
                    using (var cmd = new SqlCommand(
                        "SELECT MaHocPhan, TenMonHoc, SoTinChi, SoTinChiLyThuyet, SoTinChiThucHanh, MaTuQuan, KhoiKienThuc, LoaiHP " +
                        "FROM HocPhan WHERE HocPhanId=@hp", conn))
                    {
                        cmd.Parameters.AddWithValue("@hp", hocPhanId);
                        using (var r = cmd.ExecuteReader())
                            if (r.Read())
                            {
                                dto.MaHocPhan = r.IsDBNull(0) ? "" : r.GetString(0);
                                dto.TenHocPhan = r.IsDBNull(1) ? "" : r.GetString(1);
                                dto.SoTinChi = r.IsDBNull(2) ? (int?)null : r.GetInt32(2);
                                dto.SoTinChiLyThuyet = r.IsDBNull(3) ? (int?)null : r.GetInt32(3);
                                dto.SoTinChiThucHanh = r.IsDBNull(4) ? (int?)null : r.GetInt32(4);
                                dto.MaTuQuan = r.IsDBNull(5) ? "" : Convert.ToString(r.GetValue(5));
                                dto.KhoiKienThuc = r.IsDBNull(6) ? "" : Convert.ToString(r.GetValue(6));
                                dto.LoaiHP = r.IsDBNull(7) ? "" : Convert.ToString(r.GetValue(7));
                            }
                    }

                using (var cmd = new SqlCommand(@"
                    SELECT c.CLOId, c.MaCLO, c.MoTa, c.MucNangLuc, c.NguongDatPhanTram,
                           STUFF((
                               SELECT DISTINCT ', ' + p.MaPLO
                               FROM CLO_PLO cp
                               JOIN PLO p ON p.PLOId = cp.PLOId
                               JOIN HocPhan h ON h.HocPhanId = c.HocPhanId AND h.CTDTId = p.CTDTId
                               WHERE cp.CLOId = c.CLOId
                               ORDER BY ', ' + p.MaPLO
                               FOR XML PATH(''), TYPE).value('.', 'NVARCHAR(MAX)'), 1, 2, '') AS MaPLOs,
                           c.MucDoNangLuc_KySu, c.MucDoNangLuc_CuNhan
                    FROM CLO c
                    WHERE c.HocPhanId = @hp
                    ORDER BY c.MaCLO", conn))
                {
                    cmd.Parameters.AddWithValue("@hp", hocPhanId);
                    using (var r = cmd.ExecuteReader())
                        while (r.Read())
                        {
                            var maPLOs = (r.IsDBNull(5) ? "" : r.GetString(5))
                                .Split(new[] { ',' }, StringSplitOptions.RemoveEmptyEntries)
                                .Select(s => s.Trim())
                                .Where(s => s.Length > 0)
                                .Distinct(StringComparer.OrdinalIgnoreCase)
                                .ToList();

                            dto.CLOs.Add(new CLODTO
                            {
                                CLOId = r.GetInt32(0),
                                HocPhanId = hocPhanId,
                                MaCLO = r.IsDBNull(1) ? "" : r.GetString(1),
                                MoTa = r.IsDBNull(2) ? "" : r.GetString(2),
                                MucNangLuc = r.IsDBNull(3) ? (int?)null : r.GetInt32(3),
                                NguongDatPhanTram = r.IsDBNull(4) ? 40 : r.GetInt32(4),
                                MucTieuId = null,
                                MaMucTieu = "",
                                MaPLOs = maPLOs,
                                MucDoNangLuc_KySu = r.IsDBNull(6) ? null : r.GetString(6),
                                MucDoNangLuc_CuNhan = r.IsDBNull(7) ? null : r.GetString(7)
                            });
                        }
                }

                if (dto.DeCuongId > 0)
                {
                    using (var cmd = new SqlCommand(@"
                        SELECT ChuongId, ThuTu, TenChuong, SoTietLyThuyet, SoTietTH, SoGioTuHoc, CLODapUng, NoiDungChiTiet
                        FROM DeCuong_Chuong WHERE DeCuongId=@dc ORDER BY ThuTu, ChuongId", conn))
                    {
                        cmd.Parameters.AddWithValue("@dc", dto.DeCuongId);
                        using (var r = cmd.ExecuteReader())
                            while (r.Read())
                                dto.Chuongs.Add(new ChuongDTO
                                {
                                    ChuongId = r.GetInt32(0),
                                    ThuTu = r.GetInt32(1),
                                    TenChuong = r.IsDBNull(2) ? "" : r.GetString(2),
                                    SoTietLyThuyet = r.IsDBNull(3) ? (int?)null : r.GetInt32(3),
                                    SoTietTH = r.IsDBNull(4) ? (int?)null : r.GetInt32(4),
                                    SoGioTuHoc = r.IsDBNull(5) ? (int?)null : r.GetInt32(5),
                                    CLODapUng = r.IsDBNull(6) ? "" : r.GetString(6),
                                    NoiDungChiTiet = r.IsDBNull(7) ? "" : r.GetString(7)
                                });
                    }
                    using (var cmd = new SqlCommand(@"
                        SELECT PhuongPhapId, TenPhuongPhap, TenCachHoc, CloKienThuc, CloKyNangCaNhan, CloNhom, CloTuChu
                        FROM DeCuong_PhuongPhap WHERE DeCuongId=@dc ORDER BY PhuongPhapId", conn))
                    {
                        cmd.Parameters.AddWithValue("@dc", dto.DeCuongId);
                        using (var r = cmd.ExecuteReader())
                            while (r.Read())
                                dto.PhuongPhaps.Add(new PhuongPhapDTO
                                {
                                    PhuongPhapId = r.GetInt32(0),
                                    TenPhuongPhap = r.IsDBNull(1) ? "" : r.GetString(1),
                                    TenCachHoc = r.IsDBNull(2) ? "" : r.GetString(2),
                                    CloKienThuc = r.IsDBNull(3) ? "" : r.GetString(3),
                                    CloKyNangCaNhan = r.IsDBNull(4) ? "" : r.GetString(4),
                                    CloNhom = r.IsDBNull(5) ? "" : r.GetString(5),
                                    CloTuChu = r.IsDBNull(6) ? "" : r.GetString(6)
                                });
                    }
                    using (var cmd = new SqlCommand(
                        "SELECT TaiLieuId, ThuTu, TenTaiLieu, LoaiTaiLieu FROM DeCuong_TaiLieu WHERE DeCuongId=@dc ORDER BY ThuTu", conn))
                    {
                        cmd.Parameters.AddWithValue("@dc", dto.DeCuongId);
                        using (var r = cmd.ExecuteReader())
                            while (r.Read())
                                dto.TaiLieus.Add(new TaiLieuDTO
                                {
                                    TaiLieuId = r.GetInt32(0),
                                    ThuTu = r.GetInt32(1),
                                    TenTaiLieu = r.IsDBNull(2) ? "" : r.GetString(2),
                                    LoaiTaiLieu = r.IsDBNull(3) ? "" : r.GetString(3)
                                });
                    }
                }
            }
            return dto;
        }

        public Dictionary<string, int> LayMucDoPLO_TuMaTran(int hocPhanId)
        {
            var map = new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase);
            using (var conn = MoKetNoi())
            using (var cmd = new SqlCommand(@"
                SELECT p.MaPLO, mt.KyHieu
                FROM MaTran_HocPhan_PLO mt
                JOIN PLO p ON p.PLOId = mt.PLOId
                WHERE mt.HocPhanId = @hp AND mt.KyHieu IS NOT NULL", conn))
            {
                cmd.Parameters.AddWithValue("@hp", hocPhanId);
                using (var r = cmd.ExecuteReader())
                    while (r.Read())
                    {
                        var maPLO = r.IsDBNull(0) ? "" : r.GetString(0);
                        var mucDoRaw = r.IsDBNull(1) ? "" : r.GetString(1);
                        if (string.IsNullOrWhiteSpace(maPLO) || string.IsNullOrWhiteSpace(mucDoRaw)) continue;
                        var m = RegexMucDo.Match(mucDoRaw.Trim());
                        if (m.Success && int.TryParse(m.Groups[2].Value, out var lv) && lv > 0)
                            if (!map.ContainsKey(maPLO)) map[maPLO] = lv;
                    }
            }
            return map;
        }

        public Dictionary<string, string> LayMucDoPLO_TuMaTranRaw(int hocPhanId)
        {
            var map = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
            using (var conn = MoKetNoi())
            using (var cmd = new SqlCommand(@"
                SELECT p.MaPLO, mt.KyHieu
                FROM MaTran_HocPhan_PLO mt
                JOIN PLO p ON p.PLOId = mt.PLOId
                WHERE mt.HocPhanId = @hp AND mt.KyHieu IS NOT NULL", conn))
            {
                cmd.Parameters.AddWithValue("@hp", hocPhanId);
                using (var r = cmd.ExecuteReader())
                    while (r.Read())
                    {
                        var maPLO = r.IsDBNull(0) ? "" : r.GetString(0);
                        var mucDoRaw = r.IsDBNull(1) ? "" : r.GetString(1);
                        if (string.IsNullOrWhiteSpace(maPLO) || string.IsNullOrWhiteSpace(mucDoRaw)) continue;
                        if (!map.ContainsKey(maPLO)) map[maPLO] = mucDoRaw.Trim();
                    }
            }
            return map;
        }

        /* =====================================================
           ✅ MỚI: Kiểm tra phủ CLO (đọc thuần, không sửa data)
           - Số tiêu chí CHƯA gắn CLO trong template gốc
           - Danh sách mã CLO không được tiêu chí nào đánh giá
           ===================================================== */
        public PhuCLODTO KiemTraPhuCLO(int hocPhanId)
        {
            var kq = new PhuCLODTO();
            using (var conn = MoKetNoi())
            {
                /* (1) Đếm tiêu chí chưa gắn CLO */
                using (var c = new SqlCommand(@"
                    SELECT COUNT(*)
                    FROM TieuChiChamDiem_Mau t
                    JOIN BaiKiemTra_Mau b ON b.BaiKiemTraMauId = t.BaiKiemTraMauId
                    WHERE b.HocPhanId = @hp AND t.CLOId IS NULL
                      AND ISNULL(b.LoaiBaiKiemTra, '') <> 'ChuyenCan'   -- chuyên cần không đánh giá CLO", conn))
                {
                    c.Parameters.AddWithValue("@hp", hocPhanId);
                    kq.SoTieuChiKhongGanCLO = Convert.ToInt32(c.ExecuteScalar());
                }

                /* (2) Tìm CLO không được tiêu chí nào đánh giá */
                using (var c = new SqlCommand(@"
                    SELECT c.MaCLO
                    FROM CLO c
                    WHERE c.HocPhanId = @hp
                      AND NOT EXISTS (SELECT 1 FROM TieuChiChamDiem_Mau t WHERE t.CLOId = c.CLOId)
                    ORDER BY c.MaCLO", conn))
                {
                    c.Parameters.AddWithValue("@hp", hocPhanId);
                    using (var r = c.ExecuteReader())
                        while (r.Read())
                            kq.CLOKhongDuocDanhGia.Add(r.GetString(0));
                }
            }
            return kq;
        }

        /* =====================================================
           2. LƯU ĐỀ CƯƠNG (bản toàn khối)
           ===================================================== */
        public void Luu(DeCuongDTO dto, int nguoiDungId)
        {
            using (var conn = MoKetNoi())
            using (var tran = conn.BeginTransaction())
            {
                try
                {
                    bool laMoi = dto.DeCuongId <= 0;

                    int hocPhanId;
                    using (var c = new SqlCommand("SELECT HocPhanId FROM HocPhan WHERE HocPhanId=@hp", conn, tran))
                    {
                        c.Parameters.AddWithValue("@hp", dto.HocPhanId);
                        var v = c.ExecuteScalar();
                        if (v == null) throw new BusinessException("Không tìm thấy học phần.");
                        hocPhanId = (int)v;
                    }

                    int deCuongId = dto.DeCuongId;
                    if (laMoi)
                    {
                        using (var c = new SqlCommand(@"
                            INSERT INTO DeCuongHocPhan
                              (HocPhanId, TenTiengAnh, SoTietLyThuyet, SoTietTH, SoGioTuHoc,
                               MoTaHocPhan, HocPhanTienQuyet, HocPhanHocTruoc, HocPhanSongHanh,
                               TrangThai, NguoiLapId, HinhThucGiangDay)
                            VALUES (@hp,@anh,@lt,@th,@th2,@moTa,@tq,@tt,@sh,N'DuThao',@nlap,@htgd);
                            SELECT SCOPE_IDENTITY();", conn, tran))
                        {
                            BindParamsDeCuong(c, dto, nguoiDungId);
                            deCuongId = Convert.ToInt32(c.ExecuteScalar());
                            dto.DeCuongId = deCuongId;
                        }
                    }
                    else
                    {
                        using (var c = new SqlCommand(@"
                            UPDATE DeCuongHocPhan SET
                              TenTiengAnh=@anh,
                              SoTietLyThuyet=@lt, SoTietTH=@th, SoGioTuHoc=@th2,
                              MoTaHocPhan=@moTa, HocPhanTienQuyet=@tq,
                              HocPhanHocTruoc=@tt, HocPhanSongHanh=@sh, HinhThucGiangDay = @htgd
                            WHERE DeCuongId=@dc", conn, tran))
                        {
                            BindParamsDeCuong(c, dto, nguoiDungId);
                            c.Parameters.AddWithValue("@dc", deCuongId);
                            c.ExecuteNonQuery();
                        }
                    }

                    foreach (var clo in dto.CLOs ?? new List<CLODTO>())
                    {
                        if (clo.CLOId <= 0) continue;

                        clo.MaPLOs = (clo.MaPLOs ?? new List<string>())
                            .Where(s => !string.IsNullOrWhiteSpace(s))
                            .Select(s => s.Trim().ToUpperInvariant())
                            .Distinct(StringComparer.OrdinalIgnoreCase)
                            .ToList();

                        if (!clo.MucNangLuc.HasValue)
                        {
                            var mucChon = clo.MucDoNangLuc_KySu ?? clo.MucDoNangLuc_CuNhan;
                            if (!string.IsNullOrWhiteSpace(mucChon) && mucChon.Length >= 2)
                            {
                                int so;
                                if (int.TryParse(mucChon.Substring(1), out so))
                                    clo.MucNangLuc = so;
                            }
                        }

                        using (var c = new SqlCommand("sp_CNHP_CapNhatChiTietCLO", conn, tran))
                        {
                            c.CommandType = CommandType.StoredProcedure;
                            c.Parameters.AddWithValue("@NguoiDungId", nguoiDungId);
                            c.Parameters.AddWithValue("@CLOId", clo.CLOId);
                            c.Parameters.AddWithValue("@MoTa", (object)clo.MoTa ?? DBNull.Value);
                            c.Parameters.AddWithValue("@MucNangLuc", (object)clo.MucNangLuc ?? DBNull.Value);
                            c.Parameters.AddWithValue("@MucDoKySu", (object)clo.MucDoNangLuc_KySu ?? DBNull.Value);
                            c.Parameters.AddWithValue("@MucDoCuNhan", (object)clo.MucDoNangLuc_CuNhan ?? DBNull.Value);
                            c.Parameters.AddWithValue("@NguongDat", clo.NguongDatPhanTram);
                            c.Parameters.AddWithValue("@MucTieuId", (object)DBNull.Value);
                            c.Parameters.AddWithValue("@DanhSachMaPLO",
                                clo.MaPLOs.Count == 0 ? (object)"" : string.Join(",", clo.MaPLOs));
                            c.ExecuteNonQuery();
                        }

                        GhiCLO_PLO(conn, tran, clo.CLOId, clo.MaPLOs);
                    }

                    SyncChuong(conn, tran, deCuongId, dto.Chuongs ?? new List<ChuongDTO>());
                    SyncPhuongPhap(conn, tran, deCuongId, dto.PhuongPhaps ?? new List<PhuongPhapDTO>());
                    SyncTaiLieu(conn, tran, deCuongId, dto.TaiLieus ?? new List<TaiLieuDTO>());

                    using (var c = new SqlCommand(
                        "INSERT INTO LichSuDuyetDeCuong (DeCuongId, HanhDong, NguoiDungId, GhiChu) VALUES (@dc,@hd,@nd,@gc)", conn, tran))
                    {
                        c.Parameters.AddWithValue("@dc", deCuongId);
                        c.Parameters.AddWithValue("@hd", laMoi ? "Tao" : "Sua");
                        c.Parameters.AddWithValue("@nd", nguoiDungId);
                        c.Parameters.AddWithValue("@gc", "Lưu đề cương");
                        c.ExecuteNonQuery();
                    }

                    tran.Commit();
                }
                catch { tran.Rollback(); throw; }
            }
        }

        private static void GhiCLO_PLO(SqlConnection conn, SqlTransaction tran, int cloId, List<string> maPLOs)
        {
            using (var c = new SqlCommand("DELETE FROM CLO_PLO WHERE CLOId = @clo", conn, tran))
            {
                c.Parameters.AddWithValue("@clo", cloId);
                c.ExecuteNonQuery();
            }
            if (maPLOs == null || maPLOs.Count == 0) return;

            var paramNames = new List<string>();
            using (var c = new SqlCommand())
            {
                c.Connection = conn;
                c.Transaction = tran;
                int idx = 0;
                foreach (var ma in maPLOs.Where(m => !string.IsNullOrWhiteSpace(m)).Distinct(StringComparer.OrdinalIgnoreCase))
                {
                    var pn = "@p" + idx++;
                    paramNames.Add(pn);
                    c.Parameters.AddWithValue(pn, ma.Trim());
                }
                if (paramNames.Count == 0) return;

                c.CommandText = $@"
                    INSERT INTO CLO_PLO (CLOId, PLOId)
                    SELECT @clo, p.PLOId
                    FROM PLO p
                    WHERE p.MaPLO IN ({string.Join(",", paramNames)})
                      -- chỉ PLO thuộc CTĐT của học phần chứa CLO (mã PLO trùng ở mọi CTĐT)
                      AND p.CTDTId = (SELECT hp.CTDTId FROM CLO c JOIN HocPhan hp ON hp.HocPhanId = c.HocPhanId WHERE c.CLOId = @clo)";
                c.Parameters.AddWithValue("@clo", cloId);
                c.ExecuteNonQuery();
            }
        }

        private void BindParamsDeCuong(SqlCommand c, DeCuongDTO dto, int nguoiDungId)
        {
            c.Parameters.AddWithValue("@hp", dto.HocPhanId);
            c.Parameters.AddWithValue("@anh", (object)dto.TenTiengAnh ?? DBNull.Value);
            c.Parameters.AddWithValue("@lt", (object)dto.SoTietLyThuyet ?? DBNull.Value);
            c.Parameters.AddWithValue("@th", (object)dto.SoTietTH ?? DBNull.Value);
            c.Parameters.AddWithValue("@th2", (object)dto.SoGioTuHoc ?? DBNull.Value);
            c.Parameters.AddWithValue("@moTa", (object)dto.MoTaHocPhan ?? DBNull.Value);
            c.Parameters.AddWithValue("@tq", (object)dto.HocPhanTienQuyet ?? DBNull.Value);
            c.Parameters.AddWithValue("@tt", (object)dto.HocPhanHocTruoc ?? DBNull.Value);
            c.Parameters.AddWithValue("@sh", (object)dto.HocPhanSongHanh ?? DBNull.Value);
            c.Parameters.AddWithValue("@nlap", nguoiDungId);
            c.Parameters.AddWithValue("@htgd", (object)dto.HinhThucGiangDay ?? DBNull.Value);
        }

        private void SyncChuong(SqlConnection conn, SqlTransaction tran, int deCuongId, List<ChuongDTO> list)
        {
            using (var c = new SqlCommand("DELETE FROM DeCuong_Chuong WHERE DeCuongId=@dc", conn, tran))
            { c.Parameters.AddWithValue("@dc", deCuongId); c.ExecuteNonQuery(); }
            int stt = 1;
            foreach (var ch in list)
                using (var c = new SqlCommand(@"
                    INSERT INTO DeCuong_Chuong (DeCuongId, ThuTu, TenChuong, SoTietLyThuyet, SoTietTH, SoGioTuHoc, CLODapUng, NoiDungChiTiet)
                    VALUES (@dc,@stt,@ten,@lt,@th,@th2,@clo,@nd)", conn, tran))
                {
                    c.Parameters.AddWithValue("@dc", deCuongId);
                    c.Parameters.AddWithValue("@stt", stt++);
                    c.Parameters.AddWithValue("@ten", ch.TenChuong ?? "");
                    c.Parameters.AddWithValue("@lt", (object)ch.SoTietLyThuyet ?? DBNull.Value);
                    c.Parameters.AddWithValue("@th", (object)ch.SoTietTH ?? DBNull.Value);
                    c.Parameters.AddWithValue("@th2", (object)ch.SoGioTuHoc ?? DBNull.Value);
                    c.Parameters.AddWithValue("@clo", (object)ch.CLODapUng ?? DBNull.Value);
                    c.Parameters.AddWithValue("@nd", (object)ch.NoiDungChiTiet ?? DBNull.Value);
                    c.ExecuteNonQuery();
                }
        }

        private void SyncPhuongPhap(SqlConnection conn, SqlTransaction tran, int deCuongId, List<PhuongPhapDTO> list)
        {
            using (var c = new SqlCommand("DELETE FROM DeCuong_PhuongPhap WHERE DeCuongId=@dc", conn, tran))
            { c.Parameters.AddWithValue("@dc", deCuongId); c.ExecuteNonQuery(); }
            foreach (var pp in list)
                using (var c = new SqlCommand(@"
                    INSERT INTO DeCuong_PhuongPhap (DeCuongId, TenPhuongPhap, TenCachHoc,
                        CloKienThuc, CloKyNangCaNhan, CloNhom, CloTuChu)
                    VALUES (@dc,@pp,@ch,@kt,@kn,@nhom,@tc)", conn, tran))
                {
                    c.Parameters.AddWithValue("@dc", deCuongId);
                    c.Parameters.AddWithValue("@pp", pp.TenPhuongPhap ?? "");
                    c.Parameters.AddWithValue("@ch", pp.TenCachHoc ?? "");
                    c.Parameters.AddWithValue("@kt", (object)pp.CloKienThuc ?? DBNull.Value);
                    c.Parameters.AddWithValue("@kn", (object)pp.CloKyNangCaNhan ?? DBNull.Value);
                    c.Parameters.AddWithValue("@nhom", (object)pp.CloNhom ?? DBNull.Value);
                    c.Parameters.AddWithValue("@tc", (object)pp.CloTuChu ?? DBNull.Value);
                    c.ExecuteNonQuery();
                }
        }

        private void SyncTaiLieu(SqlConnection conn, SqlTransaction tran, int deCuongId, List<TaiLieuDTO> list)
        {
            using (var c = new SqlCommand("DELETE FROM DeCuong_TaiLieu WHERE DeCuongId=@dc", conn, tran))
            { c.Parameters.AddWithValue("@dc", deCuongId); c.ExecuteNonQuery(); }
            int stt = 1;
            foreach (var tl in list)
                using (var c = new SqlCommand(
                    "INSERT INTO DeCuong_TaiLieu (DeCuongId, ThuTu, TenTaiLieu, LoaiTaiLieu) VALUES (@dc,@stt,@ten,@loai)", conn, tran))
                {
                    c.Parameters.AddWithValue("@dc", deCuongId);
                    c.Parameters.AddWithValue("@stt", stt++);
                    c.Parameters.AddWithValue("@ten", tl.TenTaiLieu ?? "");
                    c.Parameters.AddWithValue("@loai", tl.LoaiTaiLieu ?? "ThamKhao");
                    c.ExecuteNonQuery();
                }
        }

        public string LayTrangThai(int deCuongId)
        {
            using (var conn = MoKetNoi())
            using (var c = new SqlCommand("SELECT TrangThai FROM DeCuongHocPhan WHERE DeCuongId=@dc", conn))
            {
                c.Parameters.AddWithValue("@dc", deCuongId);
                return c.ExecuteScalar() as string ?? "";
            }
        }

        public List<LichSuDuyetDeCuongDTO> LayLichSuDuyet(int deCuongId)
        {
            var list = new List<LichSuDuyetDeCuongDTO>();
            using (var conn = MoKetNoi())
            using (var cmd = new SqlCommand(@"
                SELECT s.LichSuId, s.HanhDong, nd.HoTen, s.GhiChu, s.NgayThucHien
                FROM LichSuDuyetDeCuong s
                JOIN NguoiDung nd ON nd.NguoiDungId = s.NguoiDungId
                WHERE s.DeCuongId = @dc ORDER BY s.LichSuId", conn))
            {
                cmd.Parameters.AddWithValue("@dc", deCuongId);
                using (var r = cmd.ExecuteReader())
                    while (r.Read())
                        list.Add(new LichSuDuyetDeCuongDTO
                        {
                            LichSuId = r.GetInt32(0),
                            HanhDong = r.IsDBNull(1) ? "" : r.GetString(1),
                            TenNguoi = r.IsDBNull(2) ? "" : r.GetString(2),
                            GhiChu = r.IsDBNull(3) ? "" : r.GetString(3),
                            NgayThucHien = r.GetDateTime(4)
                        });
            }
            return list;
        }

        public void GuiDuyet(int deCuongId, int nguoiDungId, string ghiChu)
        {
            using (var conn = MoKetNoi())
            using (var cmd = new SqlCommand("sp_CNHP_GuiDeCuongLenTBM", conn))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@DeCuongId", deCuongId);
                cmd.Parameters.AddWithValue("@NguoiDungId", nguoiDungId);
                cmd.Parameters.AddWithValue("@GhiChu", (object)ghiChu ?? DBNull.Value);
                cmd.ExecuteNonQuery();
            }
        }

        public void MoLaiChinhSua(int deCuongId, int nguoiDungId)
        {
            using (var conn = MoKetNoi())
            using (var tran = conn.BeginTransaction())
            {
                try
                {
                    /* (1) Đọc HocPhanId + TrangThai hiện tại */
                    int hocPhanId;
                    string tt;
                    using (var c = new SqlCommand(@"
                        SELECT HocPhanId, ISNULL(TrangThai, N'DuThao')
                        FROM DeCuongHocPhan
                        WHERE DeCuongId = @dc", conn, tran))
                    {
                        c.Parameters.AddWithValue("@dc", deCuongId);
                        using (var r = c.ExecuteReader())
                        {
                            if (!r.Read())
                                throw new BusinessException("Không tìm thấy đề cương.");
                            hocPhanId = r.GetInt32(0);
                            tt = r.GetString(1);
                        }
                    }

                    /* (2) Kiểm tra quyền CNHP */
                    using (var c = new SqlCommand("SELECT dbo.ufn_LaCNHPCuaHocPhan(@nd, @hp)", conn, tran))
                    {
                        c.Parameters.AddWithValue("@nd", nguoiDungId);
                        c.Parameters.AddWithValue("@hp", hocPhanId);
                        var ok = c.ExecuteScalar() as bool? ?? false;
                        if (!ok)
                            throw new BusinessException("Chỉ CNHP của học phần này (hoặc Admin) được mở lại đề cương.");
                    }

                    /* (3) Chặn nếu trạng thái không cho phép mở lại */
                    if (!tt.Equals("TuChoi", StringComparison.OrdinalIgnoreCase) &&
                        !tt.Equals("BCNTuChoi", StringComparison.OrdinalIgnoreCase))
                        throw new BusinessException("Chỉ mở lại được khi TBM hoặc BCN đã từ chối đề cương.");

                    /* (4) UPDATE + ghi lịch sử */
                    using (var c = new SqlCommand(@"
                        UPDATE DeCuongHocPhan
                        SET TrangThai   = N'DuThao',
                            LanPheDuyet = LanPheDuyet + 1
                        WHERE DeCuongId = @dc;

                        INSERT INTO LichSuDuyetDeCuong (DeCuongId, HanhDong, NguoiDungId, GhiChu)
                        VALUES (@dc, N'MoLai', @nd, N'Mở lại chỉnh sửa theo ý kiến từ chối');", conn, tran))
                    {
                        c.Parameters.AddWithValue("@dc", deCuongId);
                        c.Parameters.AddWithValue("@nd", nguoiDungId);
                        c.ExecuteNonQuery();
                    }

                    tran.Commit();
                }
                catch
                {
                    tran.Rollback();
                    throw;
                }
            }
        }

        public int LayHocPhanIdTheoDeCuong(int deCuongId)
        {
            using (var conn = MoKetNoi())
            using (var c = new SqlCommand("SELECT HocPhanId FROM DeCuongHocPhan WHERE DeCuongId=@dc", conn))
            {
                c.Parameters.AddWithValue("@dc", deCuongId);
                var v = c.ExecuteScalar();
                if (v == null) throw new BusinessException("Không tìm thấy đề cương.");
                return (int)v;
            }
        }

        private static int DeCuongIdTheoHocPhan(SqlConnection conn, SqlTransaction tran, int hocPhanId)
        {
            using (var c = new SqlCommand("SELECT DeCuongId FROM DeCuongHocPhan WHERE HocPhanId=@hp", conn, tran))
            {
                c.Parameters.AddWithValue("@hp", hocPhanId);
                var v = c.ExecuteScalar();
                return v == null || v == DBNull.Value ? 0 : Convert.ToInt32(v);
            }
        }

        private static void GhiLichSu(SqlConnection conn, SqlTransaction tran,
            int deCuongId, string hanhDong, int nguoiDungId, string ghiChu)
        {
            using (var c = new SqlCommand(
                "INSERT INTO LichSuDuyetDeCuong (DeCuongId, HanhDong, NguoiDungId, GhiChu) VALUES (@dc,@hd,@nd,@gc)", conn, tran))
            {
                c.Parameters.AddWithValue("@dc", deCuongId);
                c.Parameters.AddWithValue("@hd", hanhDong);
                c.Parameters.AddWithValue("@nd", nguoiDungId);
                c.Parameters.AddWithValue("@gc", ghiChu);
                c.ExecuteNonQuery();
            }
        }

        public string LayTrangThaiTheoHocPhan(int hocPhanId)
        {
            using (var conn = MoKetNoi())
            using (var c = new SqlCommand("SELECT TrangThai FROM DeCuongHocPhan WHERE HocPhanId=@hp", conn))
            {
                c.Parameters.AddWithValue("@hp", hocPhanId);
                var v = c.ExecuteScalar();
                return v == null || v == DBNull.Value ? null : v.ToString();
            }
        }

        public int LuuKhung(DeCuongDTO dto, int nguoiDungId)
        {
            using (var conn = MoKetNoi())
            using (var tran = conn.BeginTransaction())
            {
                try
                {
                    int deCuongId = DeCuongIdTheoHocPhan(conn, tran, dto.HocPhanId);
                    if (deCuongId <= 0)
                    {
                        using (var c = new SqlCommand(@"
                            INSERT INTO DeCuongHocPhan
                              (HocPhanId, TenTiengAnh, SoTietLyThuyet, SoTietTH, SoGioTuHoc,
                               MoTaHocPhan, HocPhanTienQuyet, HocPhanHocTruoc, HocPhanSongHanh,
                               TrangThai, NguoiLapId, HinhThucGiangDay)
                            VALUES (@hp,@anh,@lt,@th,@th2,@moTa,@tq,@tt,@sh,N'DuThao',@nlap,@htgd);
                            SELECT SCOPE_IDENTITY();", conn, tran))
                        {
                            BindParamsDeCuong(c, dto, nguoiDungId);
                            deCuongId = Convert.ToInt32(c.ExecuteScalar());
                        }
                    }
                    else
                    {
                        using (var c = new SqlCommand(@"
                            UPDATE DeCuongHocPhan SET
                              TenTiengAnh=@anh,
                              SoTietLyThuyet=@lt, SoTietTH=@th, SoGioTuHoc=@th2,
                              MoTaHocPhan=@moTa, HocPhanTienQuyet=@tq,
                              HocPhanHocTruoc=@tt, HocPhanSongHanh=@sh, HinhThucGiangDay = @htgd
                            WHERE DeCuongId=@dc", conn, tran))
                        {
                            BindParamsDeCuong(c, dto, nguoiDungId);
                            c.Parameters.AddWithValue("@dc", deCuongId);
                            c.ExecuteNonQuery();
                        }
                    }
                    GhiLichSu(conn, tran, deCuongId, "LuuKhung", nguoiDungId, "Lưu thông tin chung");
                    tran.Commit();
                    dto.DeCuongId = deCuongId;
                    return deCuongId;
                }
                catch { tran.Rollback(); throw; }
            }
        }

        public List<CLODTO> LuuCLO(int hocPhanId, List<CLODTO> list, int nguoiDungId)
        {
            using (var conn = MoKetNoi())
            using (var tran = conn.BeginTransaction())
            {
                try
                {
                    foreach (var clo in list ?? new List<CLODTO>())
                    {
                        if (clo.CLOId <= 0) continue;

                        clo.MaPLOs = (clo.MaPLOs ?? new List<string>())
                            .Where(s => !string.IsNullOrWhiteSpace(s))
                            .Select(s => s.Trim().ToUpperInvariant())
                            .Distinct(StringComparer.OrdinalIgnoreCase)
                            .ToList();

                        if (!clo.MucNangLuc.HasValue)
                        {
                            var mucChon = clo.MucDoNangLuc_KySu ?? clo.MucDoNangLuc_CuNhan;
                            if (!string.IsNullOrWhiteSpace(mucChon) && mucChon.Length >= 2)
                            {
                                int so;
                                if (int.TryParse(mucChon.Substring(1), out so))
                                    clo.MucNangLuc = so;
                            }
                        }

                        using (var c = new SqlCommand("sp_CNHP_CapNhatChiTietCLO", conn, tran))
                        {
                            c.CommandType = CommandType.StoredProcedure;
                            c.Parameters.AddWithValue("@NguoiDungId", nguoiDungId);
                            c.Parameters.AddWithValue("@CLOId", clo.CLOId);
                            c.Parameters.AddWithValue("@MoTa", (object)clo.MoTa ?? DBNull.Value);
                            c.Parameters.AddWithValue("@MucNangLuc", (object)clo.MucNangLuc ?? DBNull.Value);
                            c.Parameters.AddWithValue("@MucDoKySu", (object)clo.MucDoNangLuc_KySu ?? DBNull.Value);
                            c.Parameters.AddWithValue("@MucDoCuNhan", (object)clo.MucDoNangLuc_CuNhan ?? DBNull.Value);
                            c.Parameters.AddWithValue("@NguongDat", clo.NguongDatPhanTram);
                            c.Parameters.AddWithValue("@MucTieuId", (object)DBNull.Value);
                            c.Parameters.AddWithValue("@DanhSachMaPLO",
                                clo.MaPLOs.Count == 0 ? (object)"" : string.Join(",", clo.MaPLOs));
                            c.ExecuteNonQuery();
                        }

                        GhiCLO_PLO(conn, tran, clo.CLOId, clo.MaPLOs);
                    }

                    GhiLichSu(conn, tran, DeCuongIdTheoHocPhan(conn, tran, hocPhanId),
                              "LuuCLO", nguoiDungId, "Lưu khối CLO & ánh xạ PLO");

                    tran.Commit();
                    return LayTheoHocPhan(hocPhanId).CLOs;
                }
                catch { tran.Rollback(); throw; }
            }
        }

        public void LuuChuong(int hocPhanId, List<ChuongDTO> list, int nguoiDungId)
        {
            using (var conn = MoKetNoi())
            using (var tran = conn.BeginTransaction())
            {
                try
                {
                    int dcId = DeCuongIdTheoHocPhan(conn, tran, hocPhanId);
                    if (dcId <= 0) throw new BusinessException("Chưa lưu khung đề cương – hãy lưu Thông tin chung trước.");
                    SyncChuong(conn, tran, dcId, list ?? new List<ChuongDTO>());
                    GhiLichSu(conn, tran, dcId, "LuuChuong", nguoiDungId, "Lưu khối chương học");
                    tran.Commit();
                }
                catch { tran.Rollback(); throw; }
            }
        }

        public void LuuPhuongPhap(int hocPhanId, List<PhuongPhapDTO> list, int nguoiDungId)
        {
            using (var conn = MoKetNoi())
            using (var tran = conn.BeginTransaction())
            {
                try
                {
                    int dcId = DeCuongIdTheoHocPhan(conn, tran, hocPhanId);
                    if (dcId <= 0) throw new BusinessException("Chưa lưu khung đề cương – hãy lưu Thông tin chung trước.");
                    SyncPhuongPhap(conn, tran, dcId, list ?? new List<PhuongPhapDTO>());
                    GhiLichSu(conn, tran, dcId, "LuuPhuongPhap", nguoiDungId, "Lưu khối phương pháp");
                    tran.Commit();
                }
                catch { tran.Rollback(); throw; }
            }
        }

        public void LuuTaiLieu(int hocPhanId, List<TaiLieuDTO> list, int nguoiDungId)
        {
            using (var conn = MoKetNoi())
            using (var tran = conn.BeginTransaction())
            {
                try
                {
                    int dcId = DeCuongIdTheoHocPhan(conn, tran, hocPhanId);
                    if (dcId <= 0) throw new BusinessException("Chưa lưu khung đề cương – hãy lưu Thông tin chung trước.");
                    SyncTaiLieu(conn, tran, dcId, list ?? new List<TaiLieuDTO>());
                    GhiLichSu(conn, tran, dcId, "LuuTaiLieu", nguoiDungId, "Lưu khối tài liệu");
                    tran.Commit();
                }
                catch { tran.Rollback(); throw; }
            }
        }

        public List<GiangVienGanDeCuongDTO> LayGiangVienCoTheGan(int hocPhanId)
        {
            var ds = new List<GiangVienGanDeCuongDTO>();
            using (var conn = MoKetNoi())
            using (var cmd = new SqlCommand("dbo.sp_CNHP_DanhSachGiangVienCoTheGan", conn))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@HocPhanId", hocPhanId);
                using (var r = cmd.ExecuteReader())
                    while (r.Read())
                        ds.Add(new GiangVienGanDeCuongDTO
                        {
                            GiangVienId = r.GetInt32(0),
                            HoTen = r.IsDBNull(1) ? "" : r.GetString(1),
                            Email = r.IsDBNull(2) ? "" : r.GetString(2),
                            BoMon = r.IsDBNull(3) ? "" : r.GetString(3),
                            DaGan = r.GetBoolean(4),
                            NgoaiBoMon = r.FieldCount > 5 && !r.IsDBNull(5) && r.GetBoolean(5),
                            LoaiGiangVien = r.FieldCount > 6 && !r.IsDBNull(6) ? r.GetString(6) : "CoHuu",
                            DonViCongTac = r.FieldCount > 7 && !r.IsDBNull(7) ? r.GetString(7) : ""
                        });
            }
            return ds;
        }

        public void GanGiangVienVaoDeCuong(int hocPhanId, List<int> giangVienIds, int nguoiDungId)
        {
            using (var conn = MoKetNoi())
            using (var cmd = new SqlCommand("dbo.sp_CNHP_GanGiangVienVaoDeCuong", conn))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@NguoiDungId", nguoiDungId);
                cmd.Parameters.AddWithValue("@HocPhanId", hocPhanId);
                cmd.Parameters.AddWithValue("@DanhSachGiangVienId",
                    (object)(giangVienIds == null || giangVienIds.Count == 0
                             ? null : string.Join(",", giangVienIds)));
                try { cmd.ExecuteNonQuery(); }
                catch (SqlException ex) { throw new BusinessException(ex.Message); }
            }
        }

        public List<GiangVienGanDeCuongDTO> TimKiemGiangVien(int hocPhanId, string tuKhoa)
        {
            var ds = new List<GiangVienGanDeCuongDTO>();
            using (var conn = MoKetNoi())
            using (var cmd = new SqlCommand("dbo.sp_CNHP_TimKiemGiangVien", conn))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@HocPhanId", hocPhanId);
                cmd.Parameters.AddWithValue("@TuKhoa", (object)tuKhoa ?? DBNull.Value);
                using (var r = cmd.ExecuteReader())
                    while (r.Read())
                        ds.Add(new GiangVienGanDeCuongDTO
                        {
                            GiangVienId = r.GetInt32(0),
                            HoTen = r.IsDBNull(1) ? "" : r.GetString(1),
                            Email = r.IsDBNull(2) ? "" : r.GetString(2),
                            BoMon = r.IsDBNull(3) ? "" : r.GetString(3),
                            DaGan = r.GetBoolean(4),
                            LoaiGiangVien = r.FieldCount > 5 && !r.IsDBNull(5) ? r.GetString(5) : "CoHuu",
                            DonViCongTac = r.FieldCount > 6 && !r.IsDBNull(6) ? r.GetString(6) : "",
                            NgoaiBoMon = true
                        });
            }
            return ds;
        }
    }
}