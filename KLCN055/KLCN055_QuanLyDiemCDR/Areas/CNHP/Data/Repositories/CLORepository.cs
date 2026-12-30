using KLCN055_QuanLyDiemCDR.Areas.CNHP.Data.DTOs;
using KLCN055_QuanLyDiemCDR.Repositories;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;

namespace KLCN055_QuanLyDiemCDR.Areas.CNHP.Data.Repositories
{
    public interface ICLORepository
    {
        List<CLODTO> LayTheoHocPhan(int hocPhanId);
        void Luu(int hocPhanId, List<CLODTO> ds);
    }

    public class CLORepository : BaseRepository, ICLORepository
    {
        public List<CLODTO> LayTheoHocPhan(int hocPhanId)
        {
            var ds = new List<CLODTO>();
            using (var conn = MoKetNoi())
            {
                using (var cmd = new SqlCommand(
                    @"SELECT c.CLOId, c.MaCLO, c.MoTa, c.MucNangLuc, c.NguongDatPhanTram,
                             c.MucTieuId, mt.MaMucTieu,
                             c.MucDoNangLuc_KySu, c.MucDoNangLuc_CuNhan   -- ✅ MỚI
                      FROM CLO c
                      LEFT JOIN DeCuong_MucTieu mt ON mt.MucTieuId = c.MucTieuId
                      WHERE c.HocPhanId = @hp
                      ORDER BY c.CLOId", conn))
                {
                    cmd.Parameters.AddWithValue("@hp", hocPhanId);
                    using (var r = cmd.ExecuteReader())
                        while (r.Read())
                            ds.Add(new CLODTO
                            {
                                CLOId = r.GetInt32(0),
                                HocPhanId = hocPhanId,
                                MaCLO = r.GetString(1),
                                MoTa = r.IsDBNull(2) ? "" : r.GetString(2),
                                MucNangLuc = r.IsDBNull(3) ? (int?)null : r.GetInt32(3),
                                NguongDatPhanTram = r.IsDBNull(4) ? 40 : r.GetInt32(4),
                                MucTieuId = r.IsDBNull(5) ? (int?)null : r.GetInt32(5),
                                MaMucTieu = r.IsDBNull(6) ? "" : r.GetString(6),
                                // ✅ MỚI: nạp mức CNHP đã chọn để view selected đúng
                                MucDoNangLuc_KySu = r.IsDBNull(7) ? null : r.GetString(7),
                                MucDoNangLuc_CuNhan = r.IsDBNull(8) ? null : r.GetString(8),
                                MaPLOs = new List<string>()
                            });
                }

                if (ds.Count > 0)
                    using (var cmd = new SqlCommand(
                        @"SELECT cp.CLOId, p.MaPLO
                          FROM CLO_PLO cp
                          JOIN PLO p ON p.PLOId = cp.PLOId
                          JOIN CLO c ON c.CLOId = cp.CLOId
                          WHERE c.HocPhanId = @hp", conn))
                    {
                        cmd.Parameters.AddWithValue("@hp", hocPhanId);
                        using (var r = cmd.ExecuteReader())
                            while (r.Read())
                                ds.Find(x => x.CLOId == r.GetInt32(0))?.MaPLOs.Add(r.GetString(1));
                    }
            }
            return ds;
        }

        public void Luu(int hocPhanId, List<CLODTO> ds)
        {
            var dsMa = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            foreach (var c in ds)
            {
                if (string.IsNullOrWhiteSpace(c.MaCLO))
                    throw new BusinessException("Mã CLO không được trống.");
                if (!dsMa.Add(c.MaCLO.Trim()))
                    throw new BusinessException($"Trùng mã CLO: {c.MaCLO}.");
                if (c.MucNangLuc.HasValue && (c.MucNangLuc.Value < 1 || c.MucNangLuc.Value > 6))
                    throw new BusinessException($"Mức năng lực của CLO '{c.MaCLO}' phải từ 1–6.");
                if (c.NguongDatPhanTram < 1 || c.NguongDatPhanTram > 100)
                    throw new BusinessException($"Ngưỡng đạt của CLO '{c.MaCLO}' phải từ 1–100%.");
            }

            var mucTieuHopLe = new HashSet<int>();
            using (var conn0 = MoKetNoi())
            using (var cmd0 = new SqlCommand(
                @"SELECT mt.MucTieuId
                  FROM DeCuong_MucTieu mt
                  JOIN DeCuongHocPhan dc ON dc.DeCuongId = mt.DeCuongId
                  WHERE dc.HocPhanId = @hp", conn0))
            {
                cmd0.Parameters.AddWithValue("@hp", hocPhanId);
                using (var r = cmd0.ExecuteReader())
                    while (r.Read()) mucTieuHopLe.Add(r.GetInt32(0));
            }

            foreach (var c in ds)
                if (c.MucTieuId.HasValue && c.MucTieuId.Value > 0 && !mucTieuHopLe.Contains(c.MucTieuId.Value))
                    throw new BusinessException($"CLO '{c.MaCLO}' trỏ đến mục tiêu không thuộc đề cương của học phần này.");

            using (var conn = MoKetNoi())
            using (var tran = conn.BeginTransaction())
            {
                try
                {
                    var hienCo = new List<int>();
                    using (var cmd = new SqlCommand("SELECT CLOId FROM CLO WHERE HocPhanId=@hp", conn, tran))
                    {
                        cmd.Parameters.AddWithValue("@hp", hocPhanId);
                        using (var r = cmd.ExecuteReader()) while (r.Read()) hienCo.Add(r.GetInt32(0));
                    }

                    foreach (var c in ds)
                        if (c.CLOId > 0 && !hienCo.Contains(c.CLOId))
                            throw new BusinessException($"CLO id {c.CLOId} không thuộc học phần này – không thể cập nhật.");

                    foreach (var c in ds)
                    {
                        if (c.CLOId > 0 && hienCo.Contains(c.CLOId))
                        {
                            using (var cmd = new SqlCommand(
                                @"UPDATE CLO
                                  SET MaCLO=@ma, MoTa=@mt, MucNangLuc=@ml,
                                      NguongDatPhanTram=@ng, MucTieuId=@mtid,
                                      MucDoNangLuc_KySu=@mdks,              -- ✅ MỚI
                                      MucDoNangLuc_CuNhan=@mdcn             -- ✅ MỚI
                                  WHERE CLOId=@id", conn, tran))
                            {
                                cmd.Parameters.AddWithValue("@ma", c.MaCLO);
                                cmd.Parameters.AddWithValue("@mt", (object)c.MoTa ?? DBNull.Value);
                                cmd.Parameters.AddWithValue("@ml", (object)c.MucNangLuc ?? DBNull.Value);
                                cmd.Parameters.AddWithValue("@ng", c.NguongDatPhanTram);
                                cmd.Parameters.AddWithValue("@mtid", (object)c.MucTieuId ?? DBNull.Value);
                                cmd.Parameters.AddWithValue("@mdks", (object)c.MucDoNangLuc_KySu ?? DBNull.Value);   // ✅ MỚI
                                cmd.Parameters.AddWithValue("@mdcn", (object)c.MucDoNangLuc_CuNhan ?? DBNull.Value); // ✅ MỚI
                                cmd.Parameters.AddWithValue("@id", c.CLOId);
                                cmd.ExecuteNonQuery();
                            }
                            hienCo.Remove(c.CLOId);
                        }
                        else
                        {
                            using (var cmd = new SqlCommand(
                                @"INSERT INTO CLO (HocPhanId, MaCLO, MoTa, MucNangLuc,
                                                   NguongDatPhanTram, MucTieuId,
                                                   MucDoNangLuc_KySu, MucDoNangLuc_CuNhan)   -- ✅ MỚI
                                  VALUES (@hp,@ma,@mt,@ml,@ng,@mtid,@mdks,@mdcn);
                                  SELECT SCOPE_IDENTITY();", conn, tran))
                            {
                                cmd.Parameters.AddWithValue("@hp", hocPhanId);
                                cmd.Parameters.AddWithValue("@ma", c.MaCLO);
                                cmd.Parameters.AddWithValue("@mt", (object)c.MoTa ?? DBNull.Value);
                                cmd.Parameters.AddWithValue("@ml", (object)c.MucNangLuc ?? DBNull.Value);
                                cmd.Parameters.AddWithValue("@ng", c.NguongDatPhanTram);
                                cmd.Parameters.AddWithValue("@mtid", (object)c.MucTieuId ?? DBNull.Value);
                                cmd.Parameters.AddWithValue("@mdks", (object)c.MucDoNangLuc_KySu ?? DBNull.Value);   // ✅ MỚI
                                cmd.Parameters.AddWithValue("@mdcn", (object)c.MucDoNangLuc_CuNhan ?? DBNull.Value); // ✅ MỚI
                                try { c.CLOId = Convert.ToInt32(cmd.ExecuteScalar()); }
                                catch (SqlException ex) when (ex.Number == 2627 || ex.Number == 2601)
                                { throw new BusinessException($"Mã CLO '{c.MaCLO}' đã tồn tại trong học phần."); }
                            }
                        }

                        using (var cmd = new SqlCommand("DELETE FROM CLO_PLO WHERE CLOId=@id", conn, tran))
                        { cmd.Parameters.AddWithValue("@id", c.CLOId); cmd.ExecuteNonQuery(); }

                        if (c.MaPLOs != null && c.MaPLOs.Count > 0)
                        {
                            var plosDistinct = c.MaPLOs
                                .Where(m => !string.IsNullOrWhiteSpace(m))
                                .Select(m => m.Trim())
                                .Distinct(StringComparer.OrdinalIgnoreCase)
                                .ToList();

                            if (plosDistinct.Count > 0)
                                using (var cmd = new SqlCommand(
                                    @"INSERT INTO CLO_PLO (CLOId, PLOId)
                                      SELECT @id, p.PLOId FROM PLO p
                                      WHERE p.CTDTId = (SELECT CTDTId FROM HocPhan WHERE HocPhanId=@hp)
                                        AND p.MaPLO IN (SELECT value FROM STRING_SPLIT(@mas, ','))", conn, tran))
                                {
                                    cmd.Parameters.AddWithValue("@id", c.CLOId);
                                    cmd.Parameters.AddWithValue("@hp", hocPhanId);
                                    cmd.Parameters.AddWithValue("@mas", string.Join(",", plosDistinct));
                                    cmd.ExecuteNonQuery();
                                }
                        }
                    }

                    foreach (var idXoa in hienCo)
                    {
                        int soLanDung;
                        using (var cmd = new SqlCommand(
                            @"SELECT (SELECT COUNT(*) FROM TieuChiChamDiem     WHERE CLOId=@id)
                                 + (SELECT COUNT(*) FROM TieuChiChamDiem_Mau WHERE CLOId=@id)
                                 + (SELECT COUNT(*) FROM KetQuaCLO           WHERE CLOId=@id)", conn, tran))
                        {
                            cmd.Parameters.AddWithValue("@id", idXoa);
                            soLanDung = (int)cmd.ExecuteScalar();
                        }
                        if (soLanDung > 0)
                            throw new BusinessException($"Không thể xóa CLO id {idXoa}: đang được tiêu chí/kết quả sử dụng.");

                        using (var cmd = new SqlCommand(
                            "DELETE FROM CLO_PLO WHERE CLOId=@id; DELETE FROM CLO WHERE CLOId=@id;", conn, tran))
                        {
                            cmd.Parameters.AddWithValue("@id", idXoa);
                            cmd.ExecuteNonQuery();
                        }
                    }

                    tran.Commit();
                }
                catch (SqlException ex)
                {
                    tran.Rollback();
                    throw new BusinessException("Lỗi khi lưu CLO: " + ex.Message);
                }
                catch { tran.Rollback(); throw; }
            }
        }
    }
}