using System;
using System.Data;
using System.Data.SqlClient;
using KLCN055_QuanLyDiemCDR.Data;

namespace KLCN055_QuanLyDiemCDR.Helpers
{
    /// <summary>Mật khẩu dùng chung cho web (Account, Admin) và API desktop.
    /// Hash mới là PBKDF2 (PasswordHasher); hash SHA256 cũ vẫn đăng nhập được và được nâng cấp khi đăng nhập đúng.</summary>
    public static class MatKhauHelper
    {
        public const int DoDaiToiThieu = 6;

        /// <summary>Băm mật khẩu mới (PBKDF2 + salt ngẫu nhiên).</summary>
        public static string Bam(string matKhau) { return PasswordHasher.Hash(matKhau); }

        /// <summary>Kiểm tra mật khẩu rồi gọi sp_DangNhap (sp vẫn lo đếm lần sai, khóa 15 phút, khóa bởi Admin, chọn sai khoa).
        /// Trả bảng của sp_DangNhap (rỗng = sai); batBuocDoiMatKhau = sinh viên phải đổi mật khẩu trước khi dùng hệ thống.</summary>
        public static DataTable DangNhap(string taiKhoan, string matKhau, string maKhoa, out bool batBuocDoiMatKhau)
        {
            batBuocDoiMatKhau = false;
            taiKhoan = (taiKhoan ?? "").Trim();
            var tt = DbHelper.Sql("SELECT NguoiDungId, MatKhauHash, BatBuocDoiMatKhau FROM NguoiDung WHERE TaiKhoan = @tk",
                new SqlParameter("@tk", taiKhoan));
            string hashLuu = tt.Rows.Count > 0 ? DbHelper.S(tt.Rows[0]["MatKhauHash"]) : null;
            bool dung = hashLuu != null && PasswordHasher.Verify(matKhau, hashLuu);

            // Sai mật khẩu: gửi giá trị không bao giờ khớp để sp_DangNhap tự đếm lần sai và khóa
            var dt = DbHelper.Proc("sp_DangNhap",
                new SqlParameter("@TaiKhoan", taiKhoan),
                new SqlParameter("@MatKhauHash", dung ? hashLuu : "#sai#"),
                new SqlParameter("@MaKhoa", string.IsNullOrWhiteSpace(maKhoa) ? (object)DBNull.Value : maKhoa.Trim()));
            if (dt.Rows.Count == 0) return dt;

            batBuocDoiMatKhau = Convert.ToBoolean(tt.Rows[0]["BatBuocDoiMatKhau"]);
            if (PasswordHasher.IsLegacy(hashLuu))
            {
                try
                {
                    DbHelper.Sql("UPDATE NguoiDung SET MatKhauHash = @moi WHERE NguoiDungId = @id AND MatKhauHash = @cu",
                        new SqlParameter("@moi", Bam(matKhau)), new SqlParameter("@cu", hashLuu),
                        new SqlParameter("@id", Convert.ToInt32(tt.Rows[0]["NguoiDungId"])));
                }
                catch (Exception ex) { LogHeThong.GhiLoi(ex, "NangCapHashMatKhau"); }   // lần sau nâng cấp lại
            }
            return dt;
        }

        /// <summary>Người dùng tự đổi mật khẩu: trả null nếu thành công, ngược lại là thông báo lỗi. Đổi xong thì bỏ cờ bắt buộc đổi.</summary>
        public static string DoiMatKhau(int nguoiDungId, string matKhauHienTai, string matKhauMoi)
        {
            if (string.IsNullOrEmpty(matKhauMoi) || matKhauMoi.Length < DoDaiToiThieu)
                return "Mật khẩu mới phải có ít nhất " + DoDaiToiThieu + " ký tự.";
            if (matKhauMoi == matKhauHienTai) return "Mật khẩu mới phải khác mật khẩu hiện tại.";
            var dt = DbHelper.Sql("SELECT MatKhauHash FROM NguoiDung WHERE NguoiDungId = @id", new SqlParameter("@id", nguoiDungId));
            if (dt.Rows.Count == 0 || !PasswordHasher.Verify(matKhauHienTai, DbHelper.S(dt.Rows[0]["MatKhauHash"])))
                return "Mật khẩu hiện tại không đúng!";
            DbHelper.Sql("UPDATE NguoiDung SET MatKhauHash = @h, BatBuocDoiMatKhau = 0 WHERE NguoiDungId = @id",
                new SqlParameter("@h", Bam(matKhauMoi)), new SqlParameter("@id", nguoiDungId));
            return null;
        }
    }
}
