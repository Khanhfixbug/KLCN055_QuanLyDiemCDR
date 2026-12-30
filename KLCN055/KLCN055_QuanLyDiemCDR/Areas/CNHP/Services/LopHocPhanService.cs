using System;
using System.Collections.Generic;
using KLCN055_QuanLyDiemCDR.Areas.CNHP.Data.DTOs;
using KLCN055_QuanLyDiemCDR.Areas.CNHP.Data.Repositories;
using KLCN055_QuanLyDiemCDR.Repositories;

namespace KLCN055_QuanLyDiemCDR.Areas.CNHP.Services
{
    public interface ILopHocPhanService
    {
        LopHocPhanDTO LayTheoId(int lopHocPhanId);
        void CloneTemplate(int lopHocPhanId, int nguoiDungId);      // ← THÊM nguoiDungId
        void KhoaCauTruc(int lopHocPhanId, int nguoiDungId);
        void GuiCauTrucLenTBM(int lopHocPhanId, int nguoiDungId, string ghiChu = null);
        void MoLaiChinhSua(int lopHocPhanId, int nguoiDungId);
        List<LichSuDuyetCauTrucDTO> LayLichSuDuyet(int lopHocPhanId);
        void KiemTraQuyenLop(int lopHocPhanId, int nguoiDungId);
    }

    public class LopHocPhanService : ILopHocPhanService
    {
        private readonly ILopHocPhanRepository _repo = new LopHocPhanRepository();

        public LopHocPhanDTO LayTheoId(int lopHocPhanId)
        {
            KiemTraId(lopHocPhanId);
            return _repo.LayTheoId(lopHocPhanId)
                   ?? throw new BusinessException("Không tìm thấy lớp học phần.");
        }

        /* Mọi hàm ghi đều CHỐT QUYỀN trước: GV được phân công HOẶC CNHP của môn */
        public void CloneTemplate(int lopHocPhanId, int nguoiDungId)
        {
            KiemTraQuyenLop(lopHocPhanId, nguoiDungId);
            _repo.CloneTemplate(lopHocPhanId);
        }

        public void KhoaCauTruc(int lopHocPhanId, int nguoiDungId)
        {
            KiemTraQuyenLop(lopHocPhanId, nguoiDungId);
            _repo.KhoaCauTruc(lopHocPhanId, nguoiDungId);          // SP chặn != Draft
        }

        public void GuiCauTrucLenTBM(int lopHocPhanId, int nguoiDungId, string ghiChu = null)
        {
            KiemTraQuyenLop(lopHocPhanId, nguoiDungId);
            var lop = LayTheoId(lopHocPhanId);
            if (!"Locked".Equals(lop.TrangThaiCauTruc, StringComparison.OrdinalIgnoreCase))
                throw new BusinessException("Chỉ gửi duyệt được khi cấu trúc đã khóa (Locked).");
            _repo.GuiLenTBM(lopHocPhanId, nguoiDungId, ghiChu);
        }

        public void MoLaiChinhSua(int lopHocPhanId, int nguoiDungId)
        {
            KiemTraQuyenLop(lopHocPhanId, nguoiDungId);
            var lop = LayTheoId(lopHocPhanId);
            if (!"TuChoi".Equals(lop.TrangThaiCauTruc, StringComparison.OrdinalIgnoreCase))
                throw new BusinessException("Chỉ mở lại được khi TBM đã từ chối.");
            _repo.MoLaiChinhSua(lopHocPhanId, nguoiDungId);
        }

        public List<LichSuDuyetCauTrucDTO> LayLichSuDuyet(int lopHocPhanId)
        {
            KiemTraId(lopHocPhanId);
            return _repo.LayLichSuDuyet(lopHocPhanId);
        }

        public void KiemTraQuyenLop(int lopHocPhanId, int nguoiDungId)
        {
            KiemTraId(lopHocPhanId, nguoiDungId);
            if (!_repo.LaNguoiDuocPhepLop(lopHocPhanId, nguoiDungId))
                throw new BusinessException("Bạn không được phân công lớp này và không phải CNHP môn này.");
        }

        private static void KiemTraId(int lopHocPhanId, int nguoiDungId = -1)
        {
            if (lopHocPhanId <= 0) throw new BusinessException("Lớp học phần không hợp lệ.");
            if (nguoiDungId != -1 && nguoiDungId <= 0)
                throw new BusinessException("Người dùng không hợp lệ.");
        }
    }
}