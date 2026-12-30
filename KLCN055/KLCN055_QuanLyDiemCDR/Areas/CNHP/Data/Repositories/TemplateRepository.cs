using KLCN055_QuanLyDiemCDR.Areas.CNHP.Data.DTOs;
using KLCN055_QuanLyDiemCDR.Repositories;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;

namespace KLCN055_QuanLyDiemCDR.Areas.CNHP.Data.Repositories
{
    public interface ITemplateRepository
    {
        TemplateGocDTO LayTemplate(int hocPhanId);
        void LuuTemplate(TemplateGocDTO dto);
        string LopDaNhapDiemCuoiKy(int hocPhanId);
    }

    public class TemplateRepository : BaseRepository, ITemplateRepository
    {
        /* =====================================================
           1. ĐỌC TEMPLATE GỐC (bài + tiêu chí + CLO + NHÓM)
           ===================================================== */
        public TemplateGocDTO LayTemplate(int hocPhanId)
        {
            var t = new TemplateGocDTO { HocPhanId = hocPhanId };
            using (var conn = MoKetNoi())
            {
                using (var cmd = new SqlCommand(@"
                    SELECT TenMonHoc, HinhThucThiCuoiKy,
                           CAST(CASE WHEN EXISTS (SELECT 1 FROM DotThiTapTrung d WHERE d.HocPhanId = @hp AND d.TrangThai < 4)
                                     THEN 1 ELSE 0 END AS BIT)
                    FROM HocPhan WHERE HocPhanId = @hp", conn))
                {
                    cmd.Parameters.AddWithValue("@hp", hocPhanId);
                    using (var r = cmd.ExecuteReader())
                        if (r.Read())
                        {
                            t.TenHocPhan = r.IsDBNull(0) ? "" : r.GetString(0);
                            t.HinhThucThiCuoiKy = r.IsDBNull(1) ? "TaiLop" : r.GetString(1);
                            t.CoDotThiChuaCongBo = r.GetBoolean(2);
                        }
                }

                using (var cmd = new SqlCommand(@"
                    SELECT NhomDanhGiaId, MaLoaiNhom, TenNhom, ThuTu, ISNULL(TiLePhanTram, 0)
                    FROM NhomDanhGia
                    WHERE HocPhanId = @hp
                    ORDER BY ThuTu, NhomDanhGiaId", conn))
                {
                    cmd.Parameters.AddWithValue("@hp", hocPhanId);
                    using (var r = cmd.ExecuteReader())
                        while (r.Read())
                        {
                            t.NhomDanhGias.Add(new NhomDanhGiaDTO
                            {
                                NhomDanhGiaId = r.GetInt32(0),
                                HocPhanId = hocPhanId,
                                MaLoaiNhom = r.IsDBNull(1) ? "" : r.GetString(1),
                                TenNhom = r.IsDBNull(2) ? "" : r.GetString(2),
                                ThuTu = r.IsDBNull(3) ? 0 : r.GetInt32(3),
                                TyLePhanTram = r.GetDecimal(4)
                            });
                        }
                }

                var map = new Dictionary<int, BaiKiemTraMauDTO>();
                using (var cmd = new SqlCommand(@"
                    SELECT b.BaiKiemTraMauId, b.TenBaiKiemTra, b.LoaiBaiKiemTra,
                           b.TiLePhanTram, b.ThuTu, b.ThoiDiem, b.NhomDanhGiaId,
                           n.MaLoaiNhom
                    FROM BaiKiemTra_Mau b
                    LEFT JOIN NhomDanhGia n ON n.NhomDanhGiaId = b.NhomDanhGiaId
                    WHERE b.HocPhanId = @hp
                    ORDER BY b.ThuTu, b.BaiKiemTraMauId", conn))
                {
                    cmd.Parameters.AddWithValue("@hp", hocPhanId);
                    using (var r = cmd.ExecuteReader())
                        while (r.Read())
                        {
                            var b = new BaiKiemTraMauDTO
                            {
                                BaiKiemTraMauId = r.GetInt32(0),
                                TenBaiKiemTra = r.IsDBNull(1) ? "" : r.GetString(1),
                                LoaiBaiKiemTra = r.IsDBNull(2) ? "" : r.GetString(2),
                                TyLePhanTram = r.IsDBNull(3) ? 0m : r.GetDecimal(3),
                                ThuTu = r.IsDBNull(4) ? (int?)null : r.GetInt32(4),
                                ThoiDiem = r.IsDBNull(5) ? null : r.GetString(5),
                                NhomDanhGiaId = r.IsDBNull(6) ? (int?)null : r.GetInt32(6),
                                MaLoaiNhom = r.IsDBNull(7) ? null : r.GetString(7)
                            };
                            map[b.BaiKiemTraMauId] = b;
                            t.BaiKiemTra.Add(b);
                        }
                }

                if (map.Count > 0)
                    using (var cmd = new SqlCommand(@"
                        SELECT BaiKiemTraMauId, TieuChiMauId, TenTieuChi, CLOId,
                               DiemToiDa, ThuTuCot, MucNangLuc,
                               (SELECT MaCLO FROM CLO WHERE CLOId = TieuChiChamDiem_Mau.CLOId) AS MaCLO
                        FROM TieuChiChamDiem_Mau
                        WHERE BaiKiemTraMauId IN (
                            SELECT BaiKiemTraMauId FROM BaiKiemTra_Mau WHERE HocPhanId = @hp)
                        ORDER BY BaiKiemTraMauId, ThuTuCot", conn))
                    {
                        cmd.Parameters.AddWithValue("@hp", hocPhanId);
                        using (var r = cmd.ExecuteReader())
                            while (r.Read())
                            {
                                var tc = new TieuChiMauDTO
                                {
                                    TieuChiMauId = r.GetInt32(1),
                                    TenTieuChi = r.IsDBNull(2) ? "" : r.GetString(2),
                                    CLOId = r.IsDBNull(3) ? (int?)null : r.GetInt32(3),
                                    DiemToiDa = r.IsDBNull(4) ? 0m : r.GetDecimal(4),
                                    ThuTu = r.IsDBNull(5) ? (int?)null : r.GetInt32(5),
                                    MucNangLuc = r.IsDBNull(6) ? (int?)null : r.GetInt32(6),
                                    MaCLO = r.IsDBNull(7) ? "" : r.GetString(7)
                                };
                                if (map.TryGetValue(r.GetInt32(0), out var cha)) cha.TieuChi.Add(tc);
                            }
                    }
            }
            return t;
        }

        /* =====================================================
           2. LƯU TEMPLATE (transaction 4 bước theo luật R1-R4)
              - Trọng số nhóm do CNHP NHẬP TỰ DO (R1: tổng nhóm = 100%)
              - Tổng tỉ lệ các bài TRONG MỖI NHÓM = 100% (R2)
              - Mỗi bài > 0% (R3); tổng tiêu chí mỗi bài = 10 (R4)
              - Chặn xóa bài mẫu đang được lớp clone dùng
           ===================================================== */
        public void LuuTemplate(TemplateGocDTO dto)
        {
            using (var conn = MoKetNoi())
            using (var tran = conn.BeginTransaction())
            {
                try
                {
                    /* ---------- BƯỚC 1: HỌC PHẦN PHẢI TỒN TẠI ---------- */
                    using (var c = new SqlCommand("SELECT COUNT(*) FROM HocPhan WHERE HocPhanId=@hp", conn, tran))
                    {
                        c.Parameters.AddWithValue("@hp", dto.HocPhanId);
                        if ((int)c.ExecuteScalar() == 0)
                            throw new BusinessException("Không tìm thấy học phần.");
                    }

                    /* ---------- BƯỚC 2: UPSERT NHÓM ĐIỂM TỪ PAYLOAD ----------
                       Trọng số nhóm do CNHP nhập tự do (R1)
                       Khóa UPSERT: (HocPhanId, MaLoaiNhom)
                       Nếu payload rỗng → tạo 2 nhóm mặc định QT/CK với trọng số 0 */
                    if (dto.NhomDanhGias != null && dto.NhomDanhGias.Count > 0)
                    {
                        int tt = 1;
                        foreach (var n in dto.NhomDanhGias)
                        {
                            if (string.IsNullOrWhiteSpace(n.MaLoaiNhom)) continue;
                            var ma = n.MaLoaiNhom.Trim().ToUpper();

                            using (var c = new SqlCommand(@"
                                IF EXISTS (SELECT 1 FROM NhomDanhGia WHERE HocPhanId=@hp AND MaLoaiNhom=@ma)
                                    UPDATE NhomDanhGia
                                    SET TenNhom = @ten, TiLePhanTram = @tyle, ThuTu = @tt
                                    WHERE HocPhanId = @hp AND MaLoaiNhom = @ma;
                                ELSE
                                    INSERT INTO NhomDanhGia
                                        (HocPhanId, MaLoaiNhom, TenNhom, TiLePhanTram, ThuTu)
                                    VALUES (@hp, @ma, @ten, @tyle, @tt);", conn, tran))
                            {
                                c.Parameters.AddWithValue("@hp", dto.HocPhanId);
                                c.Parameters.AddWithValue("@ma", ma);
                                c.Parameters.AddWithValue("@ten", (object)n.TenNhom ?? DBNull.Value);
                                c.Parameters.AddWithValue("@tyle", n.TyLePhanTram);
                                c.Parameters.AddWithValue("@tt", tt++);
                                c.ExecuteNonQuery();
                            }
                        }

                        /* Xóa nhóm không còn trong payload — chỉ khi không còn bài nào dùng */
                        var maConLai = dto.NhomDanhGias
                            .Where(n => !string.IsNullOrWhiteSpace(n.MaLoaiNhom))
                            .Select(n => n.MaLoaiNhom.Trim().ToUpper())
                            .ToList();

                        var nhomXoa = new List<int>();
                        using (var c = new SqlCommand(
                            "SELECT NhomDanhGiaId, MaLoaiNhom FROM NhomDanhGia WHERE HocPhanId=@hp", conn, tran))
                        {
                            c.Parameters.AddWithValue("@hp", dto.HocPhanId);
                            using (var r = c.ExecuteReader())
                                while (r.Read())
                                {
                                    var ma = r.IsDBNull(1) ? "" : r.GetString(1).ToUpper();
                                    if (!maConLai.Contains(ma))
                                        nhomXoa.Add(r.GetInt32(0));
                                }
                        }

                        foreach (var idXoa in nhomXoa)
                        {
                            int soBaiDangDung;
                            using (var c = new SqlCommand(
                                "SELECT COUNT(*) FROM BaiKiemTra_Mau WHERE NhomDanhGiaId=@id", conn, tran))
                            {
                                c.Parameters.AddWithValue("@id", idXoa);
                                soBaiDangDung = (int)c.ExecuteScalar();
                            }
                            if (soBaiDangDung > 0)
                                throw new BusinessException(
                                    $"Không thể xóa nhóm id {idXoa}: còn {soBaiDangDung} bài đang dùng. Hãy di chuyển hoặc xóa bài trước.");

                            using (var c = new SqlCommand(
                                "DELETE FROM NhomDanhGia WHERE NhomDanhGiaId=@id", conn, tran))
                            {
                                c.Parameters.AddWithValue("@id", idXoa);
                                c.ExecuteNonQuery();
                            }
                        }
                    }
                    else
                    {
                        /* Fallback: payload cũ không gửi nhóm → tạo 2 nhóm mặc định QT/CK với trọng số 0
                           (Service sẽ chặn vì R1: tổng nhóm phải = 100%) */
                        using (var c = new SqlCommand(@"
                            IF NOT EXISTS (SELECT 1 FROM NhomDanhGia WHERE HocPhanId=@hp AND MaLoaiNhom='QT')
                                INSERT INTO NhomDanhGia (HocPhanId, MaLoaiNhom, TenNhom, TiLePhanTram, ThuTu)
                                VALUES (@hp, 'QT', N'QUÁ TRÌNH', 0, 1);
                            IF NOT EXISTS (SELECT 1 FROM NhomDanhGia WHERE HocPhanId=@hp AND MaLoaiNhom='CK')
                                INSERT INTO NhomDanhGia (HocPhanId, MaLoaiNhom, TenNhom, TiLePhanTram, ThuTu)
                                VALUES (@hp, 'CK', N'THI CUỐI KỲ', 0, 2);", conn, tran))
                        {
                            c.Parameters.AddWithValue("@hp", dto.HocPhanId);
                            c.ExecuteNonQuery();
                        }
                    }

                    /* ---------- BƯỚC 3: UPSERT BÀI + TIÊU CHÍ ---------- */
                    var hienCo = new List<int>();
                    using (var c = new SqlCommand("SELECT BaiKiemTraMauId FROM BaiKiemTra_Mau WHERE HocPhanId=@hp", conn, tran))
                    {
                        c.Parameters.AddWithValue("@hp", dto.HocPhanId);
                        using (var r = c.ExecuteReader()) while (r.Read()) hienCo.Add(r.GetInt32(0));
                    }

                    foreach (var b in dto.BaiKiemTra ?? new List<BaiKiemTraMauDTO>())
                    {
                        /* Ưu tiên MaLoaiNhom do người dùng chọn; fallback theo loại bài */
                        string maLoaiNhom = (b.MaLoaiNhom ?? "").Trim().ToUpper();
                        if (string.IsNullOrWhiteSpace(maLoaiNhom) ||
                            (maLoaiNhom != "QT" && maLoaiNhom != "CK" &&
                             !(dto.NhomDanhGias ?? new List<NhomDanhGiaDTO>())
                                .Any(n => string.Equals(n.MaLoaiNhom?.Trim().ToUpper(), maLoaiNhom))))
                        {
                            maLoaiNhom =
                                (b.LoaiBaiKiemTra ?? "").Equals("CaNhan", StringComparison.OrdinalIgnoreCase) ||
                                (b.LoaiBaiKiemTra ?? "").Equals("CuoiKy", StringComparison.OrdinalIgnoreCase) ||
                                (b.LoaiBaiKiemTra ?? "").Equals("DoAnCuoiKy", StringComparison.OrdinalIgnoreCase) ||
                                (b.LoaiBaiKiemTra ?? "").Equals("ThiTapTrung", StringComparison.OrdinalIgnoreCase)
                                ? "CK" : "QT";
                        }

                        int nhomId;
                        using (var c = new SqlCommand(
                            "SELECT NhomDanhGiaId FROM NhomDanhGia WHERE HocPhanId=@hp AND MaLoaiNhom=@ma", conn, tran))
                        {
                            c.Parameters.AddWithValue("@hp", dto.HocPhanId);
                            c.Parameters.AddWithValue("@ma", maLoaiNhom);
                            var v = c.ExecuteScalar();
                            if (v == null || v == DBNull.Value)
                                throw new BusinessException($"Không tìm thấy nhóm đánh giá '{maLoaiNhom}' của học phần.");
                            nhomId = Convert.ToInt32(v);
                        }

                        if (b.BaiKiemTraMauId > 0 && hienCo.Contains(b.BaiKiemTraMauId))
                        {
                            using (var c = new SqlCommand(@"
                                UPDATE BaiKiemTra_Mau
                                SET TenBaiKiemTra = @ten, LoaiBaiKiemTra = @loai,
                                    TiLePhanTram  = @tyle, ThuTu = @tt,
                                    ThoiDiem = @thoi, NhomDanhGiaId = @nhom
                                WHERE BaiKiemTraMauId = @id", conn, tran))
                            {
                                c.Parameters.AddWithValue("@ten", b.TenBaiKiemTra);
                                c.Parameters.AddWithValue("@loai", (object)b.LoaiBaiKiemTra ?? DBNull.Value);
                                c.Parameters.AddWithValue("@tyle", b.TyLePhanTram);
                                c.Parameters.AddWithValue("@tt", (object)b.ThuTu ?? DBNull.Value);
                                c.Parameters.AddWithValue("@thoi", (object)b.ThoiDiem ?? DBNull.Value);
                                c.Parameters.AddWithValue("@nhom", nhomId);
                                c.Parameters.AddWithValue("@id", b.BaiKiemTraMauId);
                                c.ExecuteNonQuery();
                            }
                            hienCo.Remove(b.BaiKiemTraMauId);
                        }
                        else
                        {
                            using (var c = new SqlCommand(@"
                                INSERT INTO BaiKiemTra_Mau
                                    (HocPhanId, NhomDanhGiaId, TenBaiKiemTra, LoaiBaiKiemTra,
                                     TiLePhanTram, ThuTu, NguoiTao, ThoiDiem)
                                VALUES (@hp,@nhom,@ten,@loai,@tyle,@tt,NULL,@thoi);
                                SELECT SCOPE_IDENTITY();", conn, tran))
                            {
                                c.Parameters.AddWithValue("@hp", dto.HocPhanId);
                                c.Parameters.AddWithValue("@nhom", nhomId);
                                c.Parameters.AddWithValue("@ten", b.TenBaiKiemTra);
                                c.Parameters.AddWithValue("@loai", (object)b.LoaiBaiKiemTra ?? DBNull.Value);
                                c.Parameters.AddWithValue("@tyle", b.TyLePhanTram);
                                c.Parameters.AddWithValue("@tt", (object)b.ThuTu ?? DBNull.Value);
                                c.Parameters.AddWithValue("@thoi", (object)b.ThoiDiem ?? DBNull.Value);
                                b.BaiKiemTraMauId = Convert.ToInt32(c.ExecuteScalar());
                            }
                        }

                        /* Bài thi tập trung: tiêu chí do đợt thi sinh theo CLO (sp_DotThi_LuuThangDiem), không ghi đè.
                           Bài vừa chuyển sang thi tập trung (chưa có đợt dùng bài này): bỏ rubric cũ để đợt thi sinh lại theo CLO. */
                        if ((b.LoaiBaiKiemTra ?? "").Equals("ThiTapTrung", StringComparison.OrdinalIgnoreCase))
                        {
                            using (var c = new SqlCommand(@"
                                IF NOT EXISTS (SELECT 1 FROM DotThiTapTrung WHERE BaiKiemTraMauId = @bai)
                                   AND EXISTS (SELECT 1 FROM TieuChiChamDiem_Mau WHERE BaiKiemTraMauId = @bai
                                               AND (TenTieuChi NOT LIKE N'Thi tập trung – %' OR CLOId IS NULL))
                                    DELETE FROM TieuChiChamDiem_Mau WHERE BaiKiemTraMauId = @bai;", conn, tran))
                            {
                                c.Parameters.AddWithValue("@bai", b.BaiKiemTraMauId);
                                c.ExecuteNonQuery();
                            }
                            continue;
                        }

                        /* Xóa tiêu chí cũ rồi ghi lại */
                        using (var c = new SqlCommand(
                            "DELETE FROM TieuChiChamDiem_Mau WHERE BaiKiemTraMauId=@bai", conn, tran))
                        {
                            c.Parameters.AddWithValue("@bai", b.BaiKiemTraMauId);
                            c.ExecuteNonQuery();
                        }

                        int stt = 1;
                        if (b.TieuChi != null)
                            foreach (var tc in b.TieuChi)
                                using (var c = new SqlCommand(@"
                                    INSERT INTO TieuChiChamDiem_Mau
                                        (BaiKiemTraMauId, ThuTuCot, TenTieuChi, CLOId, DiemToiDa, MucNangLuc)
                                    VALUES (@bai,@stt,@ten,@clo,@diem,@muc)", conn, tran))
                                {
                                    c.Parameters.AddWithValue("@bai", b.BaiKiemTraMauId);
                                    c.Parameters.AddWithValue("@stt", stt++);
                                    c.Parameters.AddWithValue("@ten", tc.TenTieuChi);
                                    c.Parameters.AddWithValue("@clo", (object)tc.CLOId ?? DBNull.Value);
                                    c.Parameters.AddWithValue("@diem", tc.DiemToiDa);
                                    c.Parameters.AddWithValue("@muc", (object)tc.MucNangLuc ?? DBNull.Value);
                                    c.ExecuteNonQuery();
                                }
                    }

                    /* ---------- BƯỚC 4: XÓA BÀI KHÔNG CÒN TRONG DTO ----------
                       Chặn xóa khi bài mẫu đang được lớp clone dùng */
                    foreach (var idXoa in hienCo)
                    {
                        int soLopDangDung;
                        using (var c = new SqlCommand(
                            "SELECT COUNT(*) FROM BaiKiemTra WHERE BaiKiemTraMauId = @id", conn, tran))
                        {
                            c.Parameters.AddWithValue("@id", idXoa);
                            soLopDangDung = (int)c.ExecuteScalar();
                        }
                        if (soLopDangDung > 0)
                            throw new BusinessException(
                                $"Không thể xóa bài mẫu id {idXoa}: đang được {soLopDangDung} lớp học phần sử dụng.");

                        using (var c = new SqlCommand(@"
                            DELETE FROM TieuChiChamDiem_Mau WHERE BaiKiemTraMauId=@id;
                            DELETE FROM BaiKiemTra_Mau       WHERE BaiKiemTraMauId=@id;", conn, tran))
                        {
                            c.Parameters.AddWithValue("@id", idXoa);
                            c.ExecuteNonQuery();
                        }
                    }

                    /* ❌ ĐÃ XÓA BƯỚC 5 CŨ: % NHÓM = Σ% BÀI THÀNH VIÊN
                       (thiết kế cũ "tổng nhóm tự sinh từ bài" đã lỗi thời —
                        nay trọng số nhóm do CNHP nhập tự do ở BƯỚC 2,
                        Service chặn khi tổng bài trong nhóm ≠ 100% (R2)) */

                    tran.Commit();
                }
                catch
                {
                    tran.Rollback();
                    throw;
                }
            }
        }

        /* Lớp chưa gửi điểm (học kỳ chưa có đợt thi) mà GV đã nhập tay điểm cuối kỳ: null nếu không có */
        public string LopDaNhapDiemCuoiKy(int hocPhanId)
        {
            // shortcut: chỉ báo tối đa 8 lớp, đủ để CNHP biết lớp nào cần xử lý
            using (var conn = MoKetNoi())
            using (var cmd = new SqlCommand(@"
                SELECT STRING_AGG(CAST(MaLopHP AS NVARCHAR(50)), ', ') FROM (
                    SELECT DISTINCT TOP 8 l.MaLopHP
                    FROM LopHocPhan l
                    JOIN BaiKiemTra b      ON b.LopHocPhanId = l.LopHocPhanId
                    JOIN NhomDanhGia n     ON n.NhomDanhGiaId = b.NhomDanhGiaId AND n.MaLoaiNhom = 'CK'
                    JOIN TieuChiChamDiem t ON t.BaiKiemTraId = b.BaiKiemTraId
                    JOIN DiemThanhPhan d   ON d.TieuChiId = t.TieuChiId
                    WHERE l.HocPhanId = @hp AND l.TrangThaiDuyetDiem = 0
                      AND NOT EXISTS (SELECT 1 FROM DotThiTapTrung dt WHERE dt.HocPhanId = l.HocPhanId AND dt.HocKyId = l.HocKyId)) s", conn))
            {
                cmd.Parameters.AddWithValue("@hp", hocPhanId);
                return cmd.ExecuteScalar() as string;
            }
        }
    }
}