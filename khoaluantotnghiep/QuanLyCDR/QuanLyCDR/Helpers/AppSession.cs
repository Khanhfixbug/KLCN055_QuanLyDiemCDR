using System;

namespace QuanLyCDR.Helpers
{
    public static class AppSession
    {
        public static int NguoiDungId { get; set; }
        public static string TaiKhoan { get; set; }
        public static string HoTen { get; set; }
        public static string VaiTro { get; set; }
        public static int? KhoaId { get; set; }

        public static bool LaAdmin => VaiTro == "Admin";
        public static bool LaBCNKhoa => VaiTro == "BCNKhoa";
        public static bool LaTBM => VaiTro == "TBM";
        public static bool LaCNHP => VaiTro == "CNHP";
        public static bool LaGiangVien => VaiTro == "GiangVien";
        public static bool LaSinhVien => VaiTro == "SinhVien";
        public static bool LaGiaoVu => VaiTro == "GiaoVu";

        // BCN KHOA nhập CTĐT
        public static bool LaNguoiNhapCTDT => LaBCNKhoa || LaAdmin;

        // NGHIỆP VỤ MỚI: BCN KHOA quản lý HỌC PHẦN (thêm/sửa/xóa/import)
        //    TBM chỉ xem + gửi yêu cầu → KHÔNG còn quyền nhập trực tiếp
        public static bool LaNguoiNhapHocPhan => LaTBM || LaBCNKhoa || LaAdmin;

        // Alias dễ đọc cho các form
        public static bool LaQuanLyHocPhan => LaNguoiNhapHocPhan;
    }
}