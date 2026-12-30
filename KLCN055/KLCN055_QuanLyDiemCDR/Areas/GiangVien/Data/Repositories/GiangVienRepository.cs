using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using KLCN055_QuanLyDiemCDR.Areas.GiangVien.Data.DTOs;
using KLCN055_QuanLyDiemCDR.Repositories;

namespace KLCN055_QuanLyDiemCDR.Areas.GiangVien.Data.Repositories
{
    public interface IGiangVienRepository
    {
        List<GVLopHocPhanDTO> LayDanhSachLop(int nguoiDungId);
        GVLopHocPhanDTO LayLopCuaGV(int lopHocPhanId, int nguoiDungId);
    }

    public class GiangVienRepository : BaseRepository, IGiangVienRepository
    {
        /* Alias cột đặt TƯỜNG MINH để MapLop đọc theo tên – thêm/bớt cột không gây trượt */
        private const string SQL_LOP =
            @"SELECT lhp.LopHocPhanId       AS LopHocPhanId,
                     lhp.MaLopHP            AS MaLopHP,
                     hp.TenMonHoc           AS TenMonHoc,
                     hp.SoTinChi            AS SoTinChi,
                     hk.HocKy               AS HocKy,
                     hk.NamHoc              AS NamHoc,
                     (SELECT COUNT(*) FROM DangKyHocPhan dk
                       WHERE dk.LopHocPhanId = lhp.LopHocPhanId) AS SiSo,
                     lhp.TrangThaiCauTrucDiem AS TrangThaiCauTrucDiem,
                     lhp.TrangThaiDuyetDiem   AS TrangThaiDuyetDiem
              FROM PhanCongGiangDay pc
              JOIN GiangVien gv    ON gv.GiangVienId = pc.GiangVienId
              JOIN LopHocPhan lhp  ON lhp.LopHocPhanId = pc.LopHocPhanId
              JOIN HocPhan hp      ON hp.HocPhanId = lhp.HocPhanId
              JOIN DanhMucHocKy hk ON hk.HocKyId = lhp.HocKyId
              WHERE gv.NguoiDungId = @nd ";

        public List<GVLopHocPhanDTO> LayDanhSachLop(int nguoiDungId)
        {
            var ds = new List<GVLopHocPhanDTO>();
            using (var conn = MoKetNoi())
            using (var cmd = new SqlCommand(SQL_LOP +
                "ORDER BY hk.NamHoc DESC, hk.HocKy DESC, lhp.MaLopHP", conn))
            {
                cmd.Parameters.AddWithValue("@nd", nguoiDungId);
                using (var r = cmd.ExecuteReader())
                    while (r.Read()) ds.Add(MapLop(r));
            }
            return ds;
        }

        public GVLopHocPhanDTO LayLopCuaGV(int lopHocPhanId, int nguoiDungId)
        {
            using (var conn = MoKetNoi())
            using (var cmd = new SqlCommand(SQL_LOP + "AND lhp.LopHocPhanId = @lop", conn))
            {
                cmd.Parameters.AddWithValue("@nd", nguoiDungId);
                cmd.Parameters.AddWithValue("@lop", lopHocPhanId);
                using (var r = cmd.ExecuteReader())
                    return r.Read() ? MapLop(r) : null;
            }
        }

        /* =========================================================
           MAP THEO TÊN CỘT + Convert/`as` an toàn kiểu
           → thêm/bớt cột trong SELECT KHÔNG còn gây InvalidCastException
           ========================================================= */
        private static GVLopHocPhanDTO MapLop(IDataRecord r) => new GVLopHocPhanDTO
        {
            LopHocPhanId = Convert.ToInt32(r["LopHocPhanId"]),
            MaLopHP = r["MaLopHP"] as string ?? "",
            TenMonHoc = r["TenMonHoc"] as string ?? "",
            SoTinChi = r["SoTinChi"] == DBNull.Value ? 0 : Convert.ToInt32(r["SoTinChi"]),
            HocKyNamHoc = $"HK{r["HocKy"]} – {r["NamHoc"]}",
            SiSo = r["SiSo"] == DBNull.Value ? 0 : Convert.ToInt32(r["SiSo"]),
            TrangThaiCauTruc = r["TrangThaiCauTrucDiem"] as string ?? "Draft",
            TrangThaiDuyetDiem = r["TrangThaiDuyetDiem"] == DBNull.Value
                                 ? 0 : Convert.ToInt32(r["TrangThaiDuyetDiem"])
        };
    }
}