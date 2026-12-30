using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using KLCN055_QuanLyDiemCDR.Areas.GiangVien.Data.DTOs;
using KLCN055_QuanLyDiemCDR.Repositories;

namespace KLCN055_QuanLyDiemCDR.Areas.GiangVien.Data.Repositories
{
    public interface IDiemRepository
    {
        /* ---- đọc lưới nhập điểm ---- */
        List<CauTrucDiemDTO> LayCauTruc(int lopHocPhanId);
        List<SinhVienLopDTO> LaySinhVienLop(int lopHocPhanId);
        List<DiemSVDTO> LayDiem(int lopHocPhanId);

        /* ---- lưu / chốt ---- */
        void LuuDiem(LuuDiemRequest req);
        void LuuNhieuDiem(List<LuuDiemRequest> ds);
        void ChotDiemGuiTBM(int lopHocPhanId, int nguoiDungId);
        void GuiYeuCauMoLaiNhapDiem(int lopHocPhanId, int nguoiDungId, string lyDo);

        /* ---- 03B + 5B (tự động) ---- */
        KetQuaCLOLopDTO LayKetQuaCLO(int lopHocPhanId);
        List<ThongKeCLO_DTO> LayThongKeCLO(int lopHocPhanId);

        /* ---- ✅ CRUD tiêu chí ngay trên lưới (GV tự thêm/sửa/xóa) ---- */
        int LayLopCuaBai(int baiKiemTraId);
        int LayLopCuaTieuChi(int tieuChiId);
        List<CLOSimpleDTO> LayDanhSachCLO(int lopHocPhanId);
        Dictionary<int, Dictionary<string, decimal?>> LayDiemCLOTheoSV(int lopHocPhanId);
        int ThemTieuChi(TieuChiRequest req, int nguoiDungId);
        void SuaTieuChi(TieuChiRequest req, int nguoiDungId);
        void XoaTieuChi(int tieuChiId, int nguoiDungId);
    }

    public class DiemRepository : BaseRepository, IDiemRepository
    {
        private static string ChuTuHe10(decimal? d)
        {
            if (!d.HasValue) return null;
            if (d.Value >= 8.5m) return "A";
            if (d.Value >= 7.0m) return "B";
            if (d.Value >= 5.5m) return "C";
            if (d.Value >= 4.0m) return "D";
            return "F";
        }

        /* =========================================================
           ĐỌC CẤU TRÚC: JOIN đúng theo BaiKiemTraId (không cross-join).
           14 cột: 0..5 bài, 6..13 tiêu chí (thêm TieuChiMauId + Nguon
           để View phân biệt tiêu chí "Mẫu" vs "GV tự thêm").
           ========================================================= */
        public List<CauTrucDiemDTO> LayCauTruc(int lopHocPhanId)
        {
            var map = new Dictionary<int, CauTrucDiemDTO>();
            var ds = new List<CauTrucDiemDTO>();
            using (var conn = MoKetNoi())
            using (var cmd = new SqlCommand(
                @"SELECT b.BaiKiemTraId, b.TenBaiKiemTra, b.LoaiBaiKiemTra, b.TiLePhanTram, b.HanNopDiem,
                         ISNULL(n.TenNhom, '') AS TenNhom,
                         t.TieuChiId, t.TenTieuChi, t.DiemToiDa, c.MaCLO, c.NguongDatPhanTram, t.MucNangLuc,
                         t.TieuChiMauId,
                         CASE WHEN t.TieuChiMauId IS NULL THEN 'GV' ELSE 'Mau' END AS Nguon,
                         dbo.ufn_BaiThiTapTrung(b.BaiKiemTraId) AS ThiTapTrung
                  FROM BaiKiemTra b
                  LEFT JOIN NhomDanhGia n     ON n.NhomDanhGiaId = b.NhomDanhGiaId
                  LEFT JOIN TieuChiChamDiem t ON t.BaiKiemTraId  = b.BaiKiemTraId
                  LEFT JOIN CLO c             ON c.CLOId         = t.CLOId
                  WHERE b.LopHocPhanId = @lop
                  ORDER BY b.ThuTu, b.BaiKiemTraId, t.ThuTuCot, t.TieuChiId", conn))
            {
                cmd.Parameters.AddWithValue("@lop", lopHocPhanId);
                using (var r = cmd.ExecuteReader())
                    while (r.Read())
                    {
                        int baiId = r.GetInt32(0);
                        CauTrucDiemDTO b;
                        if (!map.TryGetValue(baiId, out b))
                        {
                            b = new CauTrucDiemDTO
                            {
                                BaiKiemTraId = baiId,
                                TenBaiKiemTra = r.IsDBNull(1) ? "" : r.GetString(1),
                                LoaiBaiKiemTra = r.IsDBNull(2) ? "" : r.GetString(2),
                                TiLePhanTram = r.IsDBNull(3) ? 0m : r.GetDecimal(3),
                                HanNopDiem = r.IsDBNull(4) ? (DateTime?)null : r.GetDateTime(4),
                                TenNhom = r.IsDBNull(5) ? "" : r.GetString(5),
                                ThiTapTrung = !r.IsDBNull(14) && r.GetBoolean(14)
                            };
                            map[baiId] = b;
                            ds.Add(b);
                        }
                        if (!r.IsDBNull(6))
                            b.TieuChi.Add(new TieuChiDiemDTO
                            {
                                TieuChiId = r.GetInt32(6),
                                TenTieuChi = r.IsDBNull(7) ? "" : r.GetString(7),
                                DiemToiDa = r.IsDBNull(8) ? 0m : r.GetDecimal(8),
                                MaCLO = r.IsDBNull(9) ? "" : r.GetString(9),
                                NguongDatPhanTram = r.IsDBNull(10) ? 40 : r.GetInt32(10),
                                MucNangLuc = r.IsDBNull(11) ? (int?)null : r.GetInt32(11),
                                TieuChiMauId = r.IsDBNull(12) ? (int?)null : r.GetInt32(12),
                                Nguon = r.IsDBNull(13) ? "" : r.GetString(13)
                            });
                    }
            }
            return ds;
        }

        public List<SinhVienLopDTO> LaySinhVienLop(int lopHocPhanId)
        {
            var ds = new List<SinhVienLopDTO>();
            using (var conn = MoKetNoi())
            using (var cmd = new SqlCommand(
                @"SELECT sv.SinhVienId, sv.MaSV, ISNULL(sv.HoLot + ' ', '') + ISNULL(sv.Ten, '') AS HoTen
                  FROM DangKyHocPhan dk
                  JOIN SinhVien sv ON sv.SinhVienId = dk.SinhVienId
                  WHERE dk.LopHocPhanId = @lop
                  ORDER BY sv.MaSV", conn))
            {
                cmd.Parameters.AddWithValue("@lop", lopHocPhanId);
                using (var r = cmd.ExecuteReader())
                    while (r.Read())
                        ds.Add(new SinhVienLopDTO
                        {
                            SinhVienId = r.GetInt32(0),
                            MaSV = r.GetString(1),
                            HoTen = r.IsDBNull(2) ? "" : r.GetString(2)
                        });
            }
            return ds;
        }

        /* =========================================================
           ĐỌC ĐIỂM: chi tiết tiêu chí + GPA 3 cột (QT/CK/GPA + chữ)
           ========================================================= */
        public List<DiemSVDTO> LayDiem(int lopHocPhanId)
        {
            var ds = new List<DiemSVDTO>();
            using (var conn = MoKetNoi())
            {
                using (var cmd = new SqlCommand(
                    @"SELECT d.SinhVienId, d.TieuChiId, d.DiemDat
                      FROM DiemThanhPhan d
                      JOIN TieuChiChamDiem t ON t.TieuChiId = d.TieuChiId
                      JOIN BaiKiemTra b      ON b.BaiKiemTraId = t.BaiKiemTraId
                      WHERE b.LopHocPhanId = @lop", conn))
                {
                    cmd.Parameters.AddWithValue("@lop", lopHocPhanId);
                    using (var r = cmd.ExecuteReader())
                        while (r.Read())
                        {
                            int svId = r.GetInt32(0);
                            var sv = ds.Find(x => x.SinhVienId == svId);
                            if (sv == null) { sv = new DiemSVDTO { SinhVienId = svId }; ds.Add(sv); }
                            sv.ChiTiet.Add(new DiemThanhPhanDTO
                            {
                                TieuChiId = r.GetInt32(1),
                                DiemDat = r.IsDBNull(2) ? (decimal?)null : r.GetDecimal(2)
                            });
                        }
                }

                using (var cmd = new SqlCommand(
                    "SELECT SinhVienId, DiemQuaTrinh, DiemCuoiKy, DiemGPATongKet " +
                    "FROM DiemGPA WHERE LopHocPhanId = @lop", conn))
                {
                    cmd.Parameters.AddWithValue("@lop", lopHocPhanId);
                    using (var r = cmd.ExecuteReader())
                        while (r.Read())
                        {
                            int svId = r.GetInt32(0);
                            var sv = ds.Find(x => x.SinhVienId == svId);
                            if (sv == null) { sv = new DiemSVDTO { SinhVienId = svId }; ds.Add(sv); }
                            decimal? tong = r.IsDBNull(3) ? (decimal?)null : r.GetDecimal(3);
                            sv.GPA = new DiemGPADTO
                            {
                                DiemQuaTrinh = r.IsDBNull(1) ? (decimal?)null : r.GetDecimal(1),
                                DiemCuoiKy = r.IsDBNull(2) ? (decimal?)null : r.GetDecimal(2),
                                DiemGPATongKet = tong,
                                DiemChu = ChuTuHe10(tong)
                            };
                        }
                }
            }
            return ds;
        }

        /* =========================================================
           LƯU ĐIỂM (upsert) + gọi SP tính lại GPA/CLO/CDR
           ========================================================= */
        public void LuuDiem(LuuDiemRequest req)
        {
            using (var conn = MoKetNoi())
            using (var tran = conn.BeginTransaction())
            {
                try
                {
                    UpsertDiemThanhPhan(req, conn, tran);
                    CapNhatTongKet(req.LopHocPhanId, conn, tran);
                    tran.Commit();
                }
                catch { tran.Rollback(); throw; }
            }
        }

        public void LuuNhieuDiem(List<LuuDiemRequest> ds)
        {
            using (var conn = MoKetNoi())
            using (var tran = conn.BeginTransaction())
            {
                try
                {
                    var lopDaTinh = new HashSet<int>();
                    foreach (var req in ds)
                    {
                        UpsertDiemThanhPhan(req, conn, tran);
                        if (lopDaTinh.Add(req.LopHocPhanId))
                            CapNhatTongKet(req.LopHocPhanId, conn, tran);
                    }
                    tran.Commit();
                }
                catch { tran.Rollback(); throw; }
            }
        }

        /* Bài cuối kỳ của đợt thi tập trung: điểm chỉ vào qua BCN công bố, GV không nhập/sửa tay */
        private static void KhongPhaiThiTapTrung(SqlConnection conn, SqlTransaction tran, string sql, int id)
        {
            using (var c = new SqlCommand("SELECT dbo.ufn_BaiThiTapTrung((" + sql + "))", conn, tran))
            {
                c.Parameters.AddWithValue("@id", id);
                var v = c.ExecuteScalar();
                if (v != null && v != DBNull.Value && Convert.ToBoolean(v))
                    throw new BusinessException("Bài này là thi tập trung: điểm lấy từ file thi do BCN Khoa công bố, giảng viên không nhập hoặc sửa tay.");
            }
        }
        private const string BaiCuaTieuChi = "SELECT BaiKiemTraId FROM TieuChiChamDiem WHERE TieuChiId = @id";

        private static void UpsertDiemThanhPhan(LuuDiemRequest req, SqlConnection conn, SqlTransaction tran)
        {
            foreach (var d in req.DiemThanhPhan)
                KhongPhaiThiTapTrung(conn, tran, BaiCuaTieuChi, d.TieuChiId);
            foreach (var d in req.DiemThanhPhan)
                using (var cmd = new SqlCommand(
                    @"UPDATE DiemThanhPhan SET DiemDat = @diem
                      WHERE SinhVienId = @sv AND TieuChiId = @tc;
                      IF @@ROWCOUNT = 0
                          INSERT INTO DiemThanhPhan (SinhVienId, TieuChiId, DiemDat)
                          VALUES (@sv, @tc, @diem);", conn, tran))
                {
                    cmd.Parameters.AddWithValue("@sv", req.SinhVienId);
                    cmd.Parameters.AddWithValue("@tc", d.TieuChiId);
                    cmd.Parameters.AddWithValue("@diem", (object)d.DiemDat ?? DBNull.Value);
                    cmd.ExecuteNonQuery();
                }
        }

        private static void CapNhatTongKet(int lopId, SqlConnection conn, SqlTransaction tran)
        {
            using (var cmd = new SqlCommand("sp_TinhKetQuaHocPhan", conn, tran))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@LopHocPhanId", lopId);
                cmd.ExecuteNonQuery();
            }
        }

        public void ChotDiemGuiTBM(int lopHocPhanId, int nguoiDungId)
        {
            using (var conn = MoKetNoi())
            using (var cmd = new SqlCommand("sp_GV_ChotDiemGuiDuyet", conn))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@LopHocPhanId", lopHocPhanId);
                cmd.Parameters.AddWithValue("@NguoiDungId", nguoiDungId);
                try { cmd.ExecuteNonQuery(); }
                catch (SqlException ex) { throw new BusinessException(ex.Message); }
            }
        }

        /// <summary>GV xin mở lại nhập điểm khi đã chốt (lớp ở 1); CNHP duyệt ở khu CNHP.</summary>
        public void GuiYeuCauMoLaiNhapDiem(int lopHocPhanId, int nguoiDungId, string lyDo)
        {
            using (var conn = MoKetNoi())
            using (var cmd = new SqlCommand("sp_GV_GuiYeuCauMoLaiNhapDiem", conn))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@LopHocPhanId", lopHocPhanId);
                cmd.Parameters.AddWithValue("@NguoiDungId", nguoiDungId);
                cmd.Parameters.AddWithValue("@LyDo", (object)lyDo ?? DBNull.Value);
                try { cmd.ExecuteNonQuery(); }
                catch (SqlException ex) { throw new BusinessException(ex.Message); }
            }
        }

        /* =========================================================
           03B: điểm TB CLO / SV + tổng kết CĐR (tự tính, không nhập tay)
           ========================================================= */
        public KetQuaCLOLopDTO LayKetQuaCLO(int lopHocPhanId)
        {
            var kq = new KetQuaCLOLopDTO();
            using (var conn = MoKetNoi())
            {
                using (var c0 = new SqlCommand("sp_TinhKetQuaHocPhan", conn))
                {
                    c0.CommandType = CommandType.StoredProcedure;
                    c0.Parameters.AddWithValue("@LopHocPhanId", lopHocPhanId);
                    c0.ExecuteNonQuery();
                }

                using (var c = new SqlCommand(
                    @"SELECT sv.SinhVienId, sv.MaSV, LTRIM(ISNULL(sv.HoLot,'') + ' ' + ISNULL(sv.Ten,'')),
                             v.CLOId, c.MaCLO, v.DiemTB_CLO_He10, v.Dat, c.NguongDatPhanTram
                      FROM v_TB_CLO_SinhVien v
                      JOIN SinhVien sv ON sv.SinhVienId = v.SinhVienId
                      JOIN CLO c       ON c.CLOId = v.CLOId
                      WHERE v.LopHocPhanId = @lop
                      ORDER BY sv.MaSV, c.MaCLO", conn))
                {
                    c.Parameters.AddWithValue("@lop", lopHocPhanId);
                    using (var r = c.ExecuteReader())
                        while (r.Read())
                            kq.CLO.Add(new KetQuaCLO_SV_DTO
                            {
                                SinhVienId = r.GetInt32(0),
                                MaSV = r.GetString(1),
                                HoTen = r.IsDBNull(2) ? "" : r.GetString(2),
                                CLOId = r.GetInt32(3),
                                MaCLO = r.GetString(4),
                                DiemCLO = r.IsDBNull(5) ? (decimal?)null : r.GetDecimal(5),
                                Dat = !r.IsDBNull(6) && r.GetInt32(6) == 1,
                                NguongDatPhanTram = r.GetInt32(7)
                            });
                }

                using (var c = new SqlCommand(
                    @"SELECT sv.SinhVienId, sv.MaSV, LTRIM(ISNULL(sv.HoLot,'') + ' ' + ISNULL(sv.Ten,'')),
                             k.GPATichLuy, k.KetQuaDatCDR
                      FROM KetQuaCDRHocPhan k
                      JOIN SinhVien sv ON sv.SinhVienId = k.SinhVienId
                      WHERE k.LopHocPhanId = @lop
                      ORDER BY sv.MaSV", conn))
                {
                    c.Parameters.AddWithValue("@lop", lopHocPhanId);
                    using (var r = c.ExecuteReader())
                        while (r.Read())
                            kq.TongKet.Add(new KetQuaTongKetDTO
                            {
                                SinhVienId = r.GetInt32(0),
                                MaSV = r.GetString(1),
                                HoTen = r.IsDBNull(2) ? "" : r.GetString(2),
                                GPATichLuy = r.IsDBNull(3) ? (decimal?)null : r.GetDecimal(3),
                                KetQuaDatCDR = r.IsDBNull(4) ? "" : r.GetString(4)
                            });
                }
            }
            return kq;
        }

        /* =========================================================
           5B: thống kê CLO của lớp
           ========================================================= */
        public List<ThongKeCLO_DTO> LayThongKeCLO(int lopHocPhanId)
        {
            var ds = new List<ThongKeCLO_DTO>();
            using (var conn = MoKetNoi())
            using (var c = new SqlCommand(
                @"SELECT CLOId, MaCLO, NguongDatPhanTram, TongSV, SoSVDat, TyLeDat, KetLuan
                  FROM v_ThongKeCLO_LopHP
                  WHERE LopHocPhanId = @lop
                  ORDER BY MaCLO", conn))
            {
                c.Parameters.AddWithValue("@lop", lopHocPhanId);
                using (var r = c.ExecuteReader())
                    while (r.Read())
                        ds.Add(new ThongKeCLO_DTO
                        {
                            CLOId = r.GetInt32(0),
                            MaCLO = r.GetString(1),
                            NguongDatPhanTram = r.GetInt32(2),
                            TongSV = r.GetInt32(3),
                            SoSVDat = r.GetInt32(4),
                            TyLeDat = r.IsDBNull(5) ? 0 : r.GetDecimal(5),
                            KetLuan = r.IsDBNull(6) ? "" : r.GetString(6)
                        });
            }
            return ds;
        }

        /* =====================================================================
           ✅✅ CRUD TIÊU CHÍ — GV tự thêm/sửa/xóa ngay trên lưới nhập điểm.
           Quy tắc:
             - Service đã gọi KiemTraMoNhap TRƯỚC khi invoke các method này.
             - Tiêu chí GV thêm => TieuChiMauId = NULL (khác tiêu chí clone mẫu).
             - Tổng DiemToiDa của bài KHÔNG bắt buộc = 10 (view tự quy đổi Σ/10).
             - Mọi thao tác tăng PhienBanCauTruc + ghi LichSuDuyetCauTruc.
             - KHÔNG đổi TrangThaiCauTrucDiem (giữ DaDuyet để lưới tiếp tục mở).
           ===================================================================== */

        public int LayLopCuaBai(int baiKiemTraId)
        {
            using (var conn = MoKetNoi())
            using (var cmd = new SqlCommand(
                "SELECT LopHocPhanId FROM BaiKiemTra WHERE BaiKiemTraId = @b", conn))
            {
                cmd.Parameters.AddWithValue("@b", baiKiemTraId);
                var v = cmd.ExecuteScalar();
                if (v == null || v == DBNull.Value) throw new BusinessException("Bài kiểm tra không tồn tại.");
                return Convert.ToInt32(v);
            }
        }

        public int LayLopCuaTieuChi(int tieuChiId)
        {
            using (var conn = MoKetNoi())
            using (var cmd = new SqlCommand(
                @"SELECT b.LopHocPhanId
                  FROM TieuChiChamDiem t
                  JOIN BaiKiemTra b ON b.BaiKiemTraId = t.BaiKiemTraId
                  WHERE t.TieuChiId = @tc", conn))
            {
                cmd.Parameters.AddWithValue("@tc", tieuChiId);
                var v = cmd.ExecuteScalar();
                if (v == null || v == DBNull.Value) throw new BusinessException("Tiêu chí không tồn tại.");
                return Convert.ToInt32(v);
            }
        }

        public List<CLOSimpleDTO> LayDanhSachCLO(int lopHocPhanId)
        {
            var ds = new List<CLOSimpleDTO>();
            using (var conn = MoKetNoi())
            using (var cmd = new SqlCommand(
                @"SELECT c.CLOId, c.MaCLO, c.MoTa, c.MucNangLuc, c.MucDoNangLuc_CuNhan,
                         (SELECT STRING_AGG(p.MaPLO, ', ') WITHIN GROUP (ORDER BY p.MaPLO)
                          FROM CLO_PLO cp JOIN PLO p ON p.PLOId = cp.PLOId WHERE cp.CLOId = c.CLOId) AS MaPLO
                  FROM CLO c
                  WHERE c.HocPhanId = (SELECT HocPhanId FROM LopHocPhan WHERE LopHocPhanId = @lop)
                  ORDER BY c.MaCLO", conn))
            {
                cmd.Parameters.AddWithValue("@lop", lopHocPhanId);
                using (var r = cmd.ExecuteReader())
                    while (r.Read())
                        ds.Add(new CLOSimpleDTO
                        {
                            CLOId = r.GetInt32(0),
                            MaCLO = r.GetString(1),
                            MoTa = r.IsDBNull(2) ? "" : r.GetString(2),
                            MucNangLuc = r.IsDBNull(3) ? (int?)null : Convert.ToInt32(r.GetValue(3)),
                            MucDo = r.IsDBNull(4) ? "" : Convert.ToString(r.GetValue(4)),
                            MaPLO = r.IsDBNull(5) ? "" : r.GetString(5)
                        });
            }
            return ds;
        }

        /// <summary>Điểm TB từng CLO (hệ 10) của mỗi SV trong lớp, từ v_TB_CLO_SinhVien. Khóa ngoài: SinhVienId, trong: MaCLO.</summary>
        public Dictionary<int, Dictionary<string, decimal?>> LayDiemCLOTheoSV(int lopHocPhanId)
        {
            var kq = new Dictionary<int, Dictionary<string, decimal?>>();
            using (var conn = MoKetNoi())
            using (var cmd = new SqlCommand(@"
                SELECT v.SinhVienId, c.MaCLO, v.DiemTB_CLO_He10
                FROM v_TB_CLO_SinhVien v JOIN CLO c ON c.CLOId = v.CLOId
                WHERE v.LopHocPhanId = @lop", conn))
            {
                cmd.Parameters.AddWithValue("@lop", lopHocPhanId);
                using (var r = cmd.ExecuteReader())
                    while (r.Read())
                    {
                        int sv = r.GetInt32(0);
                        Dictionary<string, decimal?> m;
                        if (!kq.TryGetValue(sv, out m)) { m = new Dictionary<string, decimal?>(); kq[sv] = m; }
                        m[r.GetString(1)] = r.IsDBNull(2) ? (decimal?)null : Convert.ToDecimal(r.GetValue(2));
                    }
            }
            return kq;
        }

        private static void GhiLichSuVaTangPhienBan(SqlConnection conn, SqlTransaction tran,
            int lopId, int nguoiId, string hanhdong, string ghichu)
        {
            using (var cmd = new SqlCommand(
                @"UPDATE LopHocPhan SET PhienBanCauTruc = ISNULL(PhienBanCauTruc, 0) + 1 WHERE LopHocPhanId = @lop;
                  INSERT INTO LichSuDuyetCauTruc (LopHocPhanId, HanhDong, NguoiDungId, GhiChu)
                  VALUES (@lop, @hd, @nd, @gc);", conn, tran))
            {
                cmd.Parameters.AddWithValue("@lop", lopId);
                cmd.Parameters.AddWithValue("@hd", hanhdong);
                cmd.Parameters.AddWithValue("@nd", nguoiId);
                cmd.Parameters.AddWithValue("@gc", ghichu);
                cmd.ExecuteNonQuery();
            }
        }

        private static void KiemTraCLocuaLop(SqlConnection conn, SqlTransaction tran, int lopId, int? cloId)
        {
            if (!cloId.HasValue) return;
            using (var cmd = new SqlCommand(
                @"SELECT COUNT(1) FROM CLO
                  WHERE CLOId = @clo
                    AND HocPhanId = (SELECT HocPhanId FROM LopHocPhan WHERE LopHocPhanId = @lop)", conn, tran))
            {
                cmd.Parameters.AddWithValue("@clo", cloId.Value);
                cmd.Parameters.AddWithValue("@lop", lopId);
                if (Convert.ToInt32(cmd.ExecuteScalar()) == 0)
                    throw new BusinessException("CLO chọn không thuộc học phần của lớp này.");
            }
        }

        public int ThemTieuChi(TieuChiRequest req, int nguoiDungId)
        {
            if (string.IsNullOrWhiteSpace(req.TenTieuChi)) throw new BusinessException("Tên tiêu chí không được trống.");
            if (req.DiemToiDa <= 0) throw new BusinessException("Điểm tối đa phải lớn hơn 0.");

            using (var conn = MoKetNoi())
            using (var tran = conn.BeginTransaction())
            {
                try
                {
                    int lopId;
                    using (var c = new SqlCommand(
                        "SELECT LopHocPhanId FROM BaiKiemTra WHERE BaiKiemTraId = @b", conn, tran))
                    {
                        c.Parameters.AddWithValue("@b", req.BaiKiemTraId);
                        var v = c.ExecuteScalar();
                        if (v == null || v == DBNull.Value) throw new BusinessException("Bài kiểm tra không tồn tại.");
                        lopId = Convert.ToInt32(v);
                    }

                    KhongPhaiThiTapTrung(conn, tran, "SELECT @id", req.BaiKiemTraId);
                    KiemTraCLocuaLop(conn, tran, lopId, req.CLOId);

                    int thuTu;
                    using (var c = new SqlCommand(
                        "SELECT ISNULL(MAX(ThuTuCot), 0) + 1 FROM TieuChiChamDiem WHERE BaiKiemTraId = @b", conn, tran))
                    {
                        c.Parameters.AddWithValue("@b", req.BaiKiemTraId);
                        thuTu = Convert.ToInt32(c.ExecuteScalar());
                    }

                    int newId;
                    using (var c = new SqlCommand(
                        @"INSERT INTO TieuChiChamDiem
                              (BaiKiemTraId, ThuTuCot, TenTieuChi, CLOId, DiemToiDa, TieuChiMauId, MucNangLuc)
                          VALUES (@b, @tt, @ten, @clo, @max, NULL, @muc);
                          SELECT SCOPE_IDENTITY();", conn, tran))
                    {
                        c.Parameters.AddWithValue("@b", req.BaiKiemTraId);
                        c.Parameters.AddWithValue("@tt", thuTu);
                        c.Parameters.AddWithValue("@ten", req.TenTieuChi.Trim());
                        c.Parameters.AddWithValue("@clo", (object)req.CLOId ?? DBNull.Value);
                        c.Parameters.AddWithValue("@max", req.DiemToiDa);
                        c.Parameters.AddWithValue("@muc", (object)req.MucNangLuc ?? DBNull.Value);
                        newId = Convert.ToInt32(c.ExecuteScalar());
                    }

                    GhiLichSuVaTangPhienBan(conn, tran, lopId, nguoiDungId, "ThemTieuChi",
                        "Tieu chi \"" + req.TenTieuChi.Trim() + "\" (/" + req.DiemToiDa + ")");

                    tran.Commit();
                    return newId;
                }
                catch { tran.Rollback(); throw; }
            }
        }

        public void SuaTieuChi(TieuChiRequest req, int nguoiDungId)
        {
            if (!req.TieuChiId.HasValue) throw new BusinessException("Thiếu TieuChiId.");
            if (string.IsNullOrWhiteSpace(req.TenTieuChi)) throw new BusinessException("Tên tiêu chí không được trống.");
            if (req.DiemToiDa <= 0) throw new BusinessException("Điểm tối đa phải lớn hơn 0.");

            using (var conn = MoKetNoi())
            using (var tran = conn.BeginTransaction())
            {
                try
                {
                    int lopId;
                    using (var c = new SqlCommand(
                        @"SELECT b.LopHocPhanId
                          FROM TieuChiChamDiem t
                          JOIN BaiKiemTra b ON b.BaiKiemTraId = t.BaiKiemTraId
                          WHERE t.TieuChiId = @tc", conn, tran))
                    {
                        c.Parameters.AddWithValue("@tc", req.TieuChiId.Value);
                        var v = c.ExecuteScalar();
                        if (v == null || v == DBNull.Value) throw new BusinessException("Tiêu chí không tồn tại.");
                        lopId = Convert.ToInt32(v);
                    }

                    KhongPhaiThiTapTrung(conn, tran, BaiCuaTieuChi, req.TieuChiId.Value);
                    KiemTraCLocuaLop(conn, tran, lopId, req.CLOId);

                    using (var c = new SqlCommand(
                        @"UPDATE TieuChiChamDiem
                          SET TenTieuChi = @ten, DiemToiDa = @max, CLOId = @clo, MucNangLuc = @muc
                          WHERE TieuChiId = @tc", conn, tran))
                    {
                        c.Parameters.AddWithValue("@ten", req.TenTieuChi.Trim());
                        c.Parameters.AddWithValue("@max", req.DiemToiDa);
                        c.Parameters.AddWithValue("@clo", (object)req.CLOId ?? DBNull.Value);
                        c.Parameters.AddWithValue("@muc", (object)req.MucNangLuc ?? DBNull.Value);
                        c.Parameters.AddWithValue("@tc", req.TieuChiId.Value);
                        c.ExecuteNonQuery();
                    }

                    GhiLichSuVaTangPhienBan(conn, tran, lopId, nguoiDungId, "SuaTieuChi",
                        "Tieu chi id " + req.TieuChiId + " -> \"" + req.TenTieuChi.Trim() + "\" (/" + req.DiemToiDa + ")");

                    tran.Commit();
                }
                catch { tran.Rollback(); throw; }
            }
        }

        public void XoaTieuChi(int tieuChiId, int nguoiDungId)
        {
            using (var conn = MoKetNoi())
            using (var tran = conn.BeginTransaction())
            {
                try
                {
                    int lopId; string ten = "";
                    using (var c = new SqlCommand(
                        @"SELECT b.LopHocPhanId, t.TenTieuChi
                          FROM TieuChiChamDiem t
                          JOIN BaiKiemTra b ON b.BaiKiemTraId = t.BaiKiemTraId
                          WHERE t.TieuChiId = @tc", conn, tran))
                    {
                        c.Parameters.AddWithValue("@tc", tieuChiId);
                        using (var r = c.ExecuteReader())
                        {
                            if (!r.Read()) throw new BusinessException("Tiêu chí không tồn tại.");
                            lopId = r.GetInt32(0);
                            ten = r.IsDBNull(1) ? "" : r.GetString(1);
                        }
                    }

                    KhongPhaiThiTapTrung(conn, tran, BaiCuaTieuChi, tieuChiId);

                    using (var c = new SqlCommand(
                        "SELECT COUNT(1) FROM DiemThanhPhan WHERE TieuChiId = @tc", conn, tran))
                    {
                        c.Parameters.AddWithValue("@tc", tieuChiId);
                        if (Convert.ToInt32(c.ExecuteScalar()) > 0)
                            throw new BusinessException(
                                "Tieu chi da co diem cua sinh vien - khong the xoa. " +
                                "Hay xoa/bo trong diem truoc, hoac chi sua diem toi da.");
                    }

                    using (var c = new SqlCommand(
                        "DELETE FROM TieuChiChamDiem WHERE TieuChiId = @tc", conn, tran))
                    {
                        c.Parameters.AddWithValue("@tc", tieuChiId);
                        c.ExecuteNonQuery();
                    }

                    GhiLichSuVaTangPhienBan(conn, tran, lopId, nguoiDungId, "XoaTieuChi",
                        "Tieu chi \"" + ten + "\"");

                    tran.Commit();
                }
                catch { tran.Rollback(); throw; }
            }
        }
    }
}