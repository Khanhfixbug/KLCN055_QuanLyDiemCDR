using System;
using System.Collections.Generic;
using KLCN055_QuanLyDiemCDR.Areas.CNHP.Data.DTOs;
using KLCN055_QuanLyDiemCDR.Areas.CNHP.Data.Repositories;
using KLCN055_QuanLyDiemCDR.Repositories;

namespace KLCN055_QuanLyDiemCDR.Areas.CNHP.Services
{
    public interface IHocPhanService
    {
        List<HocPhanDTO> LayDanhSach(string tuKhoa, int? locCNHP = null);
        HocPhanDTO LayTheoId(int id);
        List<PhanCongLopDTO> LayLopHocPhan(int hocPhanId, int? hocKyId);
        void CapNhat(HocPhanDTO dto);
        void KiemTraQuyenCNHP(int hocPhanId, int nguoiDungId);
    }

    public class HocPhanService : IHocPhanService
    {
        private readonly IHocPhanRepository _repo = new HocPhanRepository();

        public List<HocPhanDTO> LayDanhSach(string tuKhoa, int? locCNHP = null)
            => _repo.LayDanhSach(string.IsNullOrWhiteSpace(tuKhoa) ? null : tuKhoa.Trim(), locCNHP);

        public HocPhanDTO LayTheoId(int id)
        {
            if (id <= 0) throw new BusinessException("HocPhanId không hợp lệ.");
            return _repo.LayTheoId(id) ?? throw new BusinessException("Không tìm thấy học phần.");
        }

        public List<PhanCongLopDTO> LayLopHocPhan(int hocPhanId, int? hocKyId)
        {
            if (hocPhanId <= 0) throw new BusinessException("HocPhanId không hợp lệ.");
            return _repo.LayLopHocPhan(hocPhanId, hocKyId);
        }

        public void CapNhat(HocPhanDTO dto)
        {
            if (dto == null) throw new BusinessException("Dữ liệu học phần rỗng.");
            if (dto.HocPhanId <= 0) throw new BusinessException("Học phần không hợp lệ.");
            if (string.IsNullOrWhiteSpace(dto.MaHocPhan))
                throw new BusinessException("Mã học phần không được trống.");
            if (string.IsNullOrWhiteSpace(dto.TenMonHoc))
                throw new BusinessException("Tên học phần không được trống.");
            if (dto.SoTinChi <= 0 || dto.SoTinChi > 10)
                throw new BusinessException("Số tín chỉ không hợp lệ (1–10).");
            if (!string.IsNullOrWhiteSpace(dto.LoaiHP))
            {
                var loai = dto.LoaiHP.Trim();
                if (!loai.Equals("Bắt buộc", StringComparison.OrdinalIgnoreCase) &&
                    !loai.Equals("Tự chọn", StringComparison.OrdinalIgnoreCase))
                    throw new BusinessException("Loại học phần phải là 'Bắt buộc' hoặc 'Tự chọn'.");
            }

            /* ✅ MỚI: tín chỉ LT/TH do TBM thiết lập — CNHP không được phá vỡ
               bất đẳng thức LT + TH = SoTinChi (CK_HocPhan_TinChiLT_TH) */
            var hienTai = _repo.LayTheoId(dto.HocPhanId)
                          ?? throw new BusinessException("Không tìm thấy học phần để cập nhật.");
            if (dto.SoTinChi != hienTai.SoTinChi)
                throw new BusinessException(
                    "Không đổi tổng số tín chỉ ở màn này. Dùng chức năng 'Điều chỉnh cơ cấu tín chỉ' (TBM) để giữ LT + TH = tổng TC.");

            _repo.CapNhat(dto);
        }

        public void KiemTraQuyenCNHP(int hocPhanId, int nguoiDungId)
        {
            if (hocPhanId <= 0) throw new BusinessException("HocPhanId không hợp lệ.");
            if (!_repo.LaCNHPCuaMon(hocPhanId, nguoiDungId))
                throw new BusinessException("Bạn không phải CNHP của học phần này.");
        }
    }
}