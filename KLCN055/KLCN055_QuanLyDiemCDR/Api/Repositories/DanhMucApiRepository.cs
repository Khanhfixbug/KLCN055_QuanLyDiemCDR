using System;
using System.Data;
using System.Data.SqlClient;
using KLCN055_QuanLyDiemCDR.Data;

namespace KLCN055_QuanLyDiemCDR.Api.Repositories
{
    /// <summary>Khoa, lớp học phần, thông báo: các câu SQL chuyển nguyên từ frmKhoa, frmLop, ThongBaoHelper của WinForms.</summary>
    public static class DanhMucApiRepository
    {
        // ---------- Khoa ----------
        public static DataTable DanhSachKhoa()
        {
            return DbHelper.Sql("SELECT KhoaId, MaKhoa, TenKhoa, MoTa FROM Khoa ORDER BY TenKhoa");
        }

        public static int ThemKhoa(string ma, string ten, string moTa)
        {
            var dt = DbHelper.Sql(
                "INSERT INTO Khoa (MaKhoa, TenKhoa, MoTa) VALUES (@ma,@ten,@mota); SELECT CAST(SCOPE_IDENTITY() AS INT) AS Id",
                new SqlParameter("@ma", ma), new SqlParameter("@ten", ten), new SqlParameter("@mota", DbHelper.O(moTa)));
            return Convert.ToInt32(dt.Rows[0]["Id"]);
        }

        public static void SuaKhoa(int id, string ma, string ten, string moTa)
        {
            DbHelper.Sql("UPDATE Khoa SET MaKhoa=@ma, TenKhoa=@ten, MoTa=@mota WHERE KhoaId=@id",
                new SqlParameter("@ma", ma), new SqlParameter("@ten", ten), new SqlParameter("@mota", DbHelper.O(moTa)),
                new SqlParameter("@id", id));
        }

        public static void XoaKhoa(int id)
        {
            DbHelper.Sql("DELETE FROM Khoa WHERE KhoaId=@id", new SqlParameter("@id", id));
        }

        // ---------- Lớp học phần ----------
        public static DataTable DanhSachLop()
        {
            return DbHelper.Sql(@"SELECT lhp.LopHocPhanId, lhp.MaLopHP, hp.MaHocPhan, hp.TenMonHoc,
        hk.HocKy, hk.NamHoc, lhp.Phong, lhp.TrangThaiCauTrucDiem
        FROM LopHocPhan lhp
        JOIN HocPhan hp ON hp.HocPhanId = lhp.HocPhanId
        JOIN DanhMucHocKy hk ON hk.HocKyId = lhp.HocKyId
        ORDER BY lhp.MaLopHP");
        }

        public static DataTable HocPhanChoCombo()
        {
            return DbHelper.Sql("SELECT HocPhanId, MaHocPhan + ' - ' + TenMonHoc AS TenHP FROM HocPhan");
        }

        public static void ThemLop(int hocPhanId, string maLop, string phong)
        {
            DbHelper.Sql(@"INSERT INTO LopHocPhan (HocPhanId, MaLopHP, HocKyId, Phong)
            VALUES (@hp, @ma, (SELECT TOP 1 HocKyId FROM DanhMucHocKy ORDER BY HocKyId), @phong);
            DECLARE @lop INT = SCOPE_IDENTITY();
            IF EXISTS (SELECT 1 FROM BaiKiemTra_Mau WHERE HocPhanId = @hp) EXEC sp_CloneTemplateVaoLop @lop;",
                new SqlParameter("@hp", hocPhanId), new SqlParameter("@ma", maLop),
                new SqlParameter("@phong", string.IsNullOrWhiteSpace(phong) ? "A.101" : phong.Trim()));
        }

        // Câu cũ của form còn đặt cột NamHoc (không có trong bảng LopHocPhan) nên chưa từng chạy được; bản này bỏ cột đó.
        public static void SuaLop(int id, int hocPhanId, string maLop, string phong)
        {
            DbHelper.Sql("UPDATE LopHocPhan SET MaLopHP=@ma, Phong=@phong, HocPhanId=@hp WHERE LopHocPhanId=@id",
                new SqlParameter("@ma", maLop), new SqlParameter("@phong", DbHelper.O(phong)),
                new SqlParameter("@hp", hocPhanId), new SqlParameter("@id", id));
        }

        public static void XoaLop(int id)
        {
            DbHelper.Sql("DELETE FROM LopHocPhan WHERE LopHocPhanId=@id", new SqlParameter("@id", id));
        }

        // ---------- Thông báo (luôn theo người gọi) ----------
        public static DataTable ThongBaoCuaNguoiDung(int nguoiDungId, bool chiChuaDoc)
        {
            return DbHelper.Proc("sp_ThongBao_CuaNguoiDung",
                new SqlParameter("@NguoiDungId", nguoiDungId), new SqlParameter("@ChiChuaDoc", chiChuaDoc));
        }

        public static void DanhDauDaDoc(int thongBaoId, int nguoiDungId)
        {
            DbHelper.Proc("sp_ThongBao_DanhDaDoc",
                new SqlParameter("@ThongBaoId", thongBaoId), new SqlParameter("@NguoiDungId", nguoiDungId));
        }
    }
}
