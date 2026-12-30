using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using KLCN055_QuanLyDiemCDR.Data;

namespace KLCN055_QuanLyDiemCDR.Areas.TBM.Data.Repositories
{
    public class HocKyDto
    {
        public int HocKyId { get; set; }
        public string Ten { get; set; }
    }

    public class LopHanNhapDiemDto
    {
        public int LopHocPhanId { get; set; }
        public int HocKyId { get; set; }
        public string MaLopHP { get; set; }
        public string MaHocPhan { get; set; }
        public string TenMonHoc { get; set; }
        public string HocKyNamHoc { get; set; }
        public int SiSo { get; set; }
        public int TrangThaiDuyetDiem { get; set; }
        public DateTime? HanNhapDiem { get; set; }
    }

    /// <summary>Hạn nhập điểm theo lớp học phần (TBM đặt cho các lớp của bộ môn mình).</summary>
    public class HanNhapDiemRepository
    {
        public List<HocKyDto> LayDanhSachHocKy()
        {
            var ds = new List<HocKyDto>();
            foreach (DataRow r in DbHelper.Sql(
                "SELECT HocKyId, HocKy, NamHoc FROM DanhMucHocKy ORDER BY NamHoc DESC, HocKy DESC").Rows)
                ds.Add(new HocKyDto
                {
                    HocKyId = Convert.ToInt32(r["HocKyId"]),
                    Ten = "HK" + r["HocKy"] + " - " + r["NamHoc"]
                });
            return ds;
        }

        public List<LopHanNhapDiemDto> LayDanhSachLop(int nguoiDungId, int? hocKyId)
        {
            var ds = new List<LopHanNhapDiemDto>();
            foreach (DataRow r in DbHelper.Proc("dbo.sp_TBM_DanhSachHanNhapDiem",
                new SqlParameter("@NguoiDungId", nguoiDungId),
                new SqlParameter("@HocKyId", DbHelper.O(hocKyId))).Rows)
                ds.Add(new LopHanNhapDiemDto
                {
                    LopHocPhanId = Convert.ToInt32(r["LopHocPhanId"]),
                    HocKyId = Convert.ToInt32(r["HocKyId"]),
                    MaLopHP = DbHelper.S(r["MaLopHP"]),
                    MaHocPhan = DbHelper.S(r["MaHocPhan"]),
                    TenMonHoc = DbHelper.S(r["TenMonHoc"]),
                    HocKyNamHoc = "HK" + r["HocKy"] + " - " + r["NamHoc"],
                    SiSo = Convert.ToInt32(r["SiSo"]),
                    TrangThaiDuyetDiem = Convert.ToInt32(r["TrangThaiDuyetDiem"]),
                    HanNhapDiem = r["HanNhapDiem"] == DBNull.Value ? (DateTime?)null : Convert.ToDateTime(r["HanNhapDiem"])
                });
            return ds;
        }

        public void DatHan(int nguoiDungId, int lopHocPhanId, DateTime? han)
        {
            DbHelper.Exec("dbo.sp_TBM_DatHanNhapDiem",
                new SqlParameter("@NguoiDungId", nguoiDungId),
                new SqlParameter("@LopHocPhanId", lopHocPhanId),
                new SqlParameter("@Han", System.Data.SqlDbType.Date) { Value = DbHelper.O(han) });
        }

        public int DatHanHangLoat(int nguoiDungId, int hocKyId, DateTime han, bool ghiDe)
        {
            var dt = DbHelper.Proc("dbo.sp_TBM_DatHanNhapDiemHangLoat",
                new SqlParameter("@NguoiDungId", nguoiDungId),
                new SqlParameter("@HocKyId", hocKyId),
                new SqlParameter("@Han", System.Data.SqlDbType.Date) { Value = han },
                new SqlParameter("@GhiDe", ghiDe));
            return dt.Rows.Count == 0 ? 0 : Convert.ToInt32(dt.Rows[0][0]);
        }
    }
}
