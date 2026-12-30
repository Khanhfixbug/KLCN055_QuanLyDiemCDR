using System;
using System.Collections.Generic;
using KLCN055_QuanLyDiemCDR.Areas.GiangVien.Data.DTOs;
using KLCN055_QuanLyDiemCDR.Areas.GiangVien.Data.Repositories;
using KLCN055_QuanLyDiemCDR.Repositories;

namespace KLCN055_QuanLyDiemCDR.Areas.GiangVien.Services
{
    public interface IGiangVienService
    {
        List<GVLopHocPhanDTO> LayDanhSachLop(int nguoiDungId);
        GVLopHocPhanDTO LayLopVaKiemTraQuyen(int lopHocPhanId, int nguoiDungId);
    }

    public class GiangVienService : IGiangVienService
    {
        private readonly IGiangVienRepository _repo = new GiangVienRepository();

        public List<GVLopHocPhanDTO> LayDanhSachLop(int nguoiDungId)
        {
            if (nguoiDungId <= 0) throw new BusinessException("Phiên đăng nhập không hợp lệ.");
            return _repo.LayDanhSachLop(nguoiDungId);
        }

        public GVLopHocPhanDTO LayLopVaKiemTraQuyen(int lopHocPhanId, int nguoiDungId)
        {
            if (lopHocPhanId <= 0) throw new BusinessException("Lớp học phần không hợp lệ.");
            return _repo.LayLopCuaGV(lopHocPhanId, nguoiDungId)
                   ?? throw new BusinessException("Bạn không được phân công giảng dạy lớp này.");
        }
    }
}