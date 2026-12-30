using System;
using System.Collections.Generic;
using KLCN055_QuanLyDiemCDR.Areas.SinhVien.Data.DTOs;
using KLCN055_QuanLyDiemCDR.Areas.SinhVien.Data.Repositories;
using KLCN055_QuanLyDiemCDR.Repositories;

namespace KLCN055_QuanLyDiemCDR.Areas.SinhVien.Services
{
    public interface ISinhVienService
    {
        SVThongTinDTO LayThongTin(int nguoiDungId);
        List<SVLopHocPhanDTO> LayDanhSachLop(int nguoiDungId);
        SVBangDiemDTO LayBangDiem(int nguoiDungId, int lopHocPhanId);
    }

    public class SinhVienService : ISinhVienService
    {
        private readonly ISinhVienRepository _repo = new SinhVienRepository();

        /* SinhVienId LUÔN suy ra từ session – client không thể xem điểm người khác */
        private int LaySinhVienId(int nguoiDungId)
        {
            if (nguoiDungId <= 0)
                throw new BusinessException("Phiên đăng nhập không hợp lệ.");
            return _repo.LaySinhVienIdTheoNguoiDung(nguoiDungId)
                   ?? throw new BusinessException("Tài khoản chưa được liên kết với hồ sơ sinh viên.");
        }

        public SVThongTinDTO LayThongTin(int nguoiDungId)
        {
            var svId = LaySinhVienId(nguoiDungId);
            return _repo.LayThongTin(svId)
                   ?? throw new BusinessException("Không tìm thấy hồ sơ sinh viên.");
        }

        public List<SVLopHocPhanDTO> LayDanhSachLop(int nguoiDungId)
        {
            var svId = LaySinhVienId(nguoiDungId);
            return _repo.LayDanhSachLop(svId);
        }

        public SVBangDiemDTO LayBangDiem(int nguoiDungId, int lopHocPhanId)
        {
            if (lopHocPhanId <= 0)
                throw new BusinessException("Lớp học phần không hợp lệ.");

            var svId = LaySinhVienId(nguoiDungId);

            // (1) Phải đúng lớp SV đã đăng ký
            var bang = _repo.LayBangDiem(svId, lopHocPhanId);
            if (bang == null)
                throw new BusinessException("Bạn không đăng ký lớp học phần này.");

            // (2) Điểm chỉ mở sau khi BCN Khoa công bố (TrangThaiDuyetDiem = 4)
            var tt = LayTrangThaiDuyet(bang);   // đọc từ DTO header
            if (tt != 4)
                throw new BusinessException(
                    "Điểm chưa được BCN Khoa công bố – sinh viên chưa được xem. Vui lòng quay lại sau.");

            // (3) Nạp chi tiết điểm theo bài + kết quả CLO
            bang.DSBaiDiem = _repo.LayDiemTheoBai(svId, lopHocPhanId);
            bang.DSCLO = _repo.LayKetQuaCLO(svId, lopHocPhanId);
            return bang;
        }

        /* Trạng thái duyệt lấy lại từ repository danh sách lớp để không thiếu cột */
        private int LayTrangThaiDuyet(SVBangDiemDTO bang)
        {
            var ds = _repo.LayDanhSachLop(bang.LopHocPhanId > 0
                        ? LaySinhVienIdTheoBang(bang) : 0);
            foreach (var l in ds)
                if (l.LopHocPhanId == bang.LopHocPhanId) return l.TrangThaiDuyetDiem;
            return 0;
        }

        private int LaySinhVienIdTheoBang(SVBangDiemDTO bang) => bang.LopHocPhanId; // placeholder – xem ghi chú
    }
}