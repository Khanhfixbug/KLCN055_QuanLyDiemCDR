using System;
using System.Collections.Generic;

namespace KLCN055_QuanLyDiemCDR.Areas.GiangVien.Data.ViewModels
{
    /* =========================================================
       ViewModel: Môn học hiển thị trên màn "Đề cương học phần"
       của Giảng viên.
       ========================================================= */
    public class GvMonVM
    {
        public int HocPhanId { get; set; }
        public string MaHocPhan { get; set; }
        public string TenMonHoc { get; set; }
        public int? DeCuongId { get; set; }
        public string TrangThai { get; set; }
        public DateTime? NgayDuyet { get; set; }
        public int? LanPheDuyet { get; set; }

        /* ✅ FIX: GV chỉ được tải đề cương khi BCN Khoa đã PHÊ DUYỆT CHÍNH THỨC.
           Các mốc trước đó (DaDuyet / ChoDuyetBCN) là nội bộ CNHP↔TBMBCN,
           GV chưa được tiếp cận bản Word. */
        public bool DaDuyet =>
            !string.IsNullOrWhiteSpace(TrangThai) &&
            string.Equals(TrangThai.Trim(), "ChinhThuc", StringComparison.OrdinalIgnoreCase);

        /* ✅ MỚI: Helper lấy nhãn trạng thái thân thiện cho View */
        public string NhanTrangThai
        {
            get
            {
                if (string.IsNullOrWhiteSpace(TrangThai)) return "Chưa có đề cương";
                switch (TrangThai.Trim())
                {
                    case "DuThao": return "Dự thảo";
                    case "ChoDuyet": return "Chờ TBM duyệt";
                    case "TuChoi": return "TBM từ chối";
                    case "DaDuyet": return "TBM đã ký – chờ BCN";
                    case "ChoDuyetBCN": return "Chờ BCN duyệt";
                    case "BCNTuChoi": return "BCN từ chối";
                    case "ChinhThuc": return "Đã chính thức (BCN duyệt)";
                    default: return TrangThai;
                }
            }
        }
    }

    /* =========================================================
       ViewModel: Thông báo dành cho Giảng viên
       ========================================================= */
    public class ThongBaoVM
    {
        public int ThongBaoId { get; set; }
        public string NoiDung { get; set; }
        public DateTime NgayGui { get; set; }
        public int? DeCuongId { get; set; }
    }
}