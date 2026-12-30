using KLCN055_QuanLyDiemCDR.Areas.GiangVien.Data.DTOs;
using KLCN055_QuanLyDiemCDR.Areas.GiangVien.Data.Repositories;
using KLCN055_QuanLyDiemCDR.Repositories;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Transactions; // ✅ MỚI: Cho TransactionScope

namespace KLCN055_QuanLyDiemCDR.Areas.GiangVien.Services
{
    public interface IDiemService
    {
        BangDiemLopDTO LayBangDiem(int lopHocPhanId, int nguoiDungId);
        void Luu(LuuDiemRequest dto, int nguoiDungId);
        void LuuNhieuDiem(List<LuuDiemRequest> ds, int nguoiDungId);
        void ChotDiemGuiTBM(int lopHocPhanId, int nguoiDungId);
        void XinMoLaiNhapDiem(int lopHocPhanId, int nguoiDungId, string lyDo);
        Dictionary<int, Dictionary<string, decimal?>> LayDiemCLOTheoSV(int lopHocPhanId);
        KetQuaCLOLopDTO LayKetQuaCLO(int lopHocPhanId, int nguoiDungId);
        List<ThongKeCLO_DTO> LayThongKeCLO(int lopHocPhanId, int nguoiDungId);
    }

    public class DiemService : IDiemService
    {
        private readonly IDiemRepository _repo = new DiemRepository();
        private readonly IGiangVienService _gvSvc = new GiangVienService();

        public KetQuaCLOLopDTO LayKetQuaCLO(int lopHocPhanId, int nguoiDungId)
        {
            _gvSvc.LayLopVaKiemTraQuyen(lopHocPhanId, nguoiDungId);
            return _repo.LayKetQuaCLO(lopHocPhanId);
        }

        public List<ThongKeCLO_DTO> LayThongKeCLO(int lopHocPhanId, int nguoiDungId)
        {
            _gvSvc.LayLopVaKiemTraQuyen(lopHocPhanId, nguoiDungId);
            return _repo.LayThongKeCLO(lopHocPhanId);
        }

        public BangDiemLopDTO LayBangDiem(int lopHocPhanId, int nguoiDungId)
        {
            _gvSvc.LayLopVaKiemTraQuyen(lopHocPhanId, nguoiDungId);
            return new BangDiemLopDTO
            {
                LopHocPhanId = lopHocPhanId,
                CauTruc = _repo.LayCauTruc(lopHocPhanId),
                SinhViens = _repo.LaySinhVienLop(lopHocPhanId),
                DS = _repo.LayDiem(lopHocPhanId),
                DanhSachCLO = _repo.LayDanhSachCLO(lopHocPhanId)
            };
        }

        public void Luu(LuuDiemRequest dto, int nguoiDungId)
        {
            if (dto == null) throw new BusinessException("Dữ liệu điểm rỗng.");
            KiemTraMoNhap(dto.LopHocPhanId, nguoiDungId);
            KiemTraKhoangDiem(dto.LopHocPhanId, new List<LuuDiemRequest> { dto });
            _repo.LuuNhieuDiem(new List<LuuDiemRequest> { dto });
        }

        public void LuuNhieuDiem(List<LuuDiemRequest> ds, int nguoiDungId)
        {
            if (ds == null || ds.Count == 0)
                throw new BusinessException("Danh sách điểm rỗng.");

            int lopHocPhanId = ds[0].LopHocPhanId;
            if (ds.Any(x => x.LopHocPhanId != lopHocPhanId))
                throw new BusinessException("Danh sách điểm chứa dữ liệu của nhiều lớp học phần khác nhau. Vui lòng gửi từng lớp một.");

            KiemTraMoNhap(lopHocPhanId, nguoiDungId);
            KiemTraKhoangDiem(lopHocPhanId, ds);

            // Không bọc TransactionScope: repository tự mở SqlTransaction, lồng scope sẽ lỗi
            _repo.LuuNhieuDiem(ds);
        }

        public void ChotDiemGuiTBM(int lopHocPhanId, int nguoiDungId)
        {
            var lop = _gvSvc.LayLopVaKiemTraQuyen(lopHocPhanId, nguoiDungId);
            if (lop.TrangThaiDuyetDiem != 0)
                throw new BusinessException("Điểm đã gửi duyệt/công bố – không thể chốt lại.");

            _repo.ChotDiemGuiTBM(lopHocPhanId, nguoiDungId);
        }

        public Dictionary<int, Dictionary<string, decimal?>> LayDiemCLOTheoSV(int lopHocPhanId)
        {
            return _repo.LayDiemCLOTheoSV(lopHocPhanId);
        }

        public void XinMoLaiNhapDiem(int lopHocPhanId, int nguoiDungId, string lyDo)
        {
            _gvSvc.LayLopVaKiemTraQuyen(lopHocPhanId, nguoiDungId);
            _repo.GuiYeuCauMoLaiNhapDiem(lopHocPhanId, nguoiDungId, lyDo);
        }

        private void KiemTraMoNhap(int lopHocPhanId, int nguoiDungId)
        {
            var lop = _gvSvc.LayLopVaKiemTraQuyen(lopHocPhanId, nguoiDungId);
            if (!lop.ChoPhepNhapDiem)
                throw new BusinessException(
                    "Lớp chưa được mở nhập điểm (cấu trúc chưa được TBM duyệt hoặc điểm đã chốt/công bố).");
        }

        private void KiemTraKhoangDiem(int lopHocPhanId, List<LuuDiemRequest> ds)
        {
            var toiDa = new Dictionary<int, decimal>();
            foreach (var b in _repo.LayCauTruc(lopHocPhanId))
            {
                if (b.TieuChi == null) continue;
                foreach (var t in b.TieuChi)
                    toiDa[t.TieuChiId] = t.DiemToiDa;
            }

            foreach (var req in ds)
            {
                if (req.DiemThanhPhan == null) continue; // ✅ Tránh NullReferenceException

                foreach (var d in req.DiemThanhPhan)
                {
                    if (d.DiemDat == null) continue;

                    if (!toiDa.TryGetValue(d.TieuChiId, out decimal max))
                        throw new BusinessException($"Tiêu chí id {d.TieuChiId} không thuộc lớp này.");

                    if (d.DiemDat < 0 || d.DiemDat > max)
                        throw new BusinessException(
                            $"Điểm tiêu chí id {d.TieuChiId} của SV {req.SinhVienId} vượt khoảng 0–{max:0.##}.");
                }
            }
        }
    }
}