using System;
using System.Collections.Generic;
using System.Linq;
using KLCN055_QuanLyDiemCDR.Areas.CNHP.Data.DTOs;
using KLCN055_QuanLyDiemCDR.Areas.CNHP.Data.Repositories;
using KLCN055_QuanLyDiemCDR.Repositories;

namespace KLCN055_QuanLyDiemCDR.Areas.CNHP.Services
{
    public interface ITemplateService
    {
        TemplateGocDTO LayTemplate(int hocPhanId);
        void LuuTemplate(TemplateGocDTO dto);
    }

    public class TemplateService : ITemplateService
    {
        private readonly ITemplateRepository _repo = new TemplateRepository();
        private readonly ICLORepository _cloRepo = new CLORepository();

        /* Whitelist loại bài — khớp ánh xạ QT/CK của repository */
        private static readonly HashSet<string> LOAI_BAI_HOP_LE =
            new HashSet<string>(StringComparer.OrdinalIgnoreCase)
            { "ChuyenCan", "BTVN", "Nhom", "DoAn", "CaNhan", "CuoiKy", "DoAnCuoiKy", "ThiTapTrung" };

        /* Loại bài thuộc nhóm THI CUỐI KỲ — dùng khi payload không ghi nhóm */
        private static readonly HashSet<string> LOAI_CUOI_KY =
            new HashSet<string>(StringComparer.OrdinalIgnoreCase)
            { "CaNhan", "CuoiKy", "DoAnCuoiKy", "ThiTapTrung" };

        /* Nhóm của bài = khung chứa bài (①/②) trên trình sửa; chỉ đoán theo loại khi thiếu nhóm */
        private static bool LaBaiCuoiKy(BaiKiemTraMauDTO b)
        {
            var nhom = (b.MaLoaiNhom ?? "").Trim().ToUpper();
            if (nhom == "CK") return true;
            if (nhom == "QT") return false;
            return !string.IsNullOrWhiteSpace(b.LoaiBaiKiemTra) && LOAI_CUOI_KY.Contains(b.LoaiBaiKiemTra.Trim());
        }

        private static bool LaLoaiThiTapTrung(string loai)
        {
            return string.Equals((loai ?? "").Trim(), "ThiTapTrung", StringComparison.OrdinalIgnoreCase);
        }

        public TemplateGocDTO LayTemplate(int hocPhanId)
        {
            if (hocPhanId <= 0) throw new BusinessException("HocPhanId không hợp lệ.");
            return _repo.LayTemplate(hocPhanId);
        }

        public void LuuTemplate(TemplateGocDTO dto)
        {
            if (dto == null) throw new BusinessException("Dữ liệu template rỗng.");
            if (dto.HocPhanId <= 0) throw new BusinessException("HocPhanId không hợp lệ.");
            if (dto.BaiKiemTra == null || dto.BaiKiemTra.Count == 0)
                throw new BusinessException("Phải có ít nhất 1 bài kiểm tra.");

            /* =====================================================
               ✅ MỚI R1: Validate tổng trọng số các NHÓM = 100%
               (lấy từ NhomDanhGias, KHÔNG phải cộng TyLePhanTram của bài)
               ===================================================== */
            if (dto.NhomDanhGias == null || dto.NhomDanhGias.Count == 0)
                throw new BusinessException("Phải khai báo ít nhất 1 nhóm đánh giá (QUÁ TRÌNH / THI CUỐI KỲ).");

            decimal tongTrongSoNhom = 0m;
            foreach (var nhom in dto.NhomDanhGias)
            {
                if (string.IsNullOrWhiteSpace(nhom.TenNhom))
                    throw new BusinessException("Tên nhóm đánh giá không được trống.");
                if (nhom.TyLePhanTram <= 0)
                    throw new BusinessException($"Nhóm '{nhom.TenNhom}': trọng số phải > 0%.");
                if (nhom.TyLePhanTram > 100)
                    throw new BusinessException($"Nhóm '{nhom.TenNhom}': trọng số không được > 100%.");
                tongTrongSoNhom += nhom.TyLePhanTram;
            }
            if (Math.Abs(tongTrongSoNhom - 100m) > 0.01m)
                throw new BusinessException(
                    $"Tổng trọng số các nhóm phải bằng 100% — hiện tại: {tongTrongSoNhom:0.##}%.");

            /* =====================================================
               ✅ MỚI R2: Validate tổng tỉ lệ các bài TRONG MỖI NHÓM = 100%
               (QT riêng = 100%, CK riêng = 100%)
               ===================================================== */
            decimal tongQT = 0m, tongCK = 0m;
            var cloHopLe = _cloRepo.LayTheoHocPhan(dto.HocPhanId).Select(c => c.CLOId).ToHashSet();
            var tenBaiSet = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

            /* Thi tập trung do CNHP chọn ở bài cuối kỳ (TBM/BCN duyệt qua đề cương) */
            if (dto.BaiKiemTra.Any(b => LaLoaiThiTapTrung(b.LoaiBaiKiemTra) && !LaBaiCuoiKy(b)))
                throw new BusinessException("Loại \"Thi tập trung\" chỉ dùng cho bài thuộc nhóm THI CUỐI KỲ.");
            bool thiTapTrungMoi = dto.BaiKiemTra.Any(b => LaLoaiThiTapTrung(b.LoaiBaiKiemTra));
            if (thiTapTrungMoi)
            {
                int soCK = dto.BaiKiemTra.Count(LaBaiCuoiKy);
                if (soCK != 1)
                    throw new BusinessException(
                        $"Bài cuối kỳ thi tập trung thay cho cả nhóm THI CUỐI KỲ: nhóm này phải có đúng 1 bài (hiện có {soCK}).");
            }

            var cu = _repo.LayTemplate(dto.HocPhanId);
            bool thiTapTrungCu = cu.BaiKiemTra.Any(b => LaLoaiThiTapTrung(b.LoaiBaiKiemTra));
            if (thiTapTrungMoi != thiTapTrungCu)
            {
                if (cu.CoDotThiChuaCongBo)
                    throw new BusinessException(
                        "Học phần đang có đợt thi tập trung chưa công bố nên chưa đổi được hình thức thi cuối kỳ. Hoàn tất hoặc xóa đợt thi trước.");
                if (thiTapTrungMoi)
                {
                    var lop = _repo.LopDaNhapDiemCuoiKy(dto.HocPhanId);
                    if (lop != null)
                        throw new BusinessException(
                            $"GV đã nhập tay điểm cuối kỳ ở lớp: {lop}. Xóa các điểm đó trước khi chuyển bài cuối kỳ sang thi tập trung.");
                }
            }

            foreach (var b in dto.BaiKiemTra)
            {
                if (string.IsNullOrWhiteSpace(b.TenBaiKiemTra))
                    throw new BusinessException("Tên bài kiểm tra không được trống.");
                if (!tenBaiSet.Add(b.TenBaiKiemTra.Trim()))
                    throw new BusinessException($"Trùng tên bài kiểm tra: '{b.TenBaiKiemTra}'.");

                /* Chốt loại bài hợp lệ */
                if (string.IsNullOrWhiteSpace(b.LoaiBaiKiemTra) || !LOAI_BAI_HOP_LE.Contains(b.LoaiBaiKiemTra.Trim()))
                    throw new BusinessException(
                        $"Loại bài '{b.LoaiBaiKiemTra}' không hợp lệ (chấp nhận: ChuyenCan, BTVN, Nhom, DoAn, CaNhan, CuoiKy, DoAnCuoiKy, ThiTapTrung).");

                if (b.TyLePhanTram <= 0)
                    throw new BusinessException($"Tỉ lệ bài '{b.TenBaiKiemTra}' phải > 0%.");
                if (b.TyLePhanTram > 100)
                    throw new BusinessException($"Tỉ lệ bài '{b.TenBaiKiemTra}' không được > 100%.");

                /* Cộng dồn theo nhóm QT / CK */
                if (LaBaiCuoiKy(b)) tongCK += b.TyLePhanTram;
                else tongQT += b.TyLePhanTram;

                /* Tiêu chí bài thi tập trung sinh từ thang điểm CLO của đợt thi, repository không ghi đè */
                if (LaLoaiThiTapTrung(b.LoaiBaiKiemTra)) continue;

                bool laChuyenCan = b.LoaiBaiKiemTra.Trim()
                                      .Equals("ChuyenCan", StringComparison.OrdinalIgnoreCase);
                if (!laChuyenCan && (b.TieuChi == null || b.TieuChi.Count == 0))
                    throw new BusinessException($"Bài '{b.TenBaiKiemTra}' phải có ít nhất 1 tiêu chí.");
                /* Chuyên cần không đánh giá CLO */
                if (laChuyenCan && b.TieuChi != null)
                    foreach (var tc in b.TieuChi) tc.CLOId = null;

                if (b.TieuChi != null && b.TieuChi.Count > 0)
                {
                    var tenTCSet = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
                    decimal tongDiem = 0m;
                    foreach (var tc in b.TieuChi)
                    {
                        if (string.IsNullOrWhiteSpace(tc.TenTieuChi))
                            throw new BusinessException("Tên tiêu chí không được trống.");
                        if (!tenTCSet.Add(tc.TenTieuChi.Trim()))
                            throw new BusinessException($"Trùng tiêu chí trong bài '{b.TenBaiKiemTra}': '{tc.TenTieuChi}'.");
                        if (tc.DiemToiDa <= 0)
                            throw new BusinessException($"Điểm tối đa tiêu chí '{tc.TenTieuChi}' phải > 0.");
                        /* Mức năng lực 1–6 */
                        if (tc.MucNangLuc.HasValue && (tc.MucNangLuc.Value < 1 || tc.MucNangLuc.Value > 6))
                            throw new BusinessException($"Mức năng lực tiêu chí '{tc.TenTieuChi}' phải từ 1–6.");
                        if (tc.CLOId.HasValue && !cloHopLe.Contains(tc.CLOId.Value))
                            throw new BusinessException($"Tiêu chí '{tc.TenTieuChi}' gắn CLO không thuộc môn này.");
                        if (!laChuyenCan && !tc.CLOId.HasValue)
                            throw new BusinessException($"Tiêu chí '{tc.TenTieuChi}' của bài '{b.TenBaiKiemTra}' phải gắn CLO.");
                        tongDiem += tc.DiemToiDa;
                    }
                    /* R4: Rubric chuẩn trường: tổng điểm tối đa tiêu chí = 10 (thang 10 của bài) */
                    if (Math.Abs(tongDiem - 10m) > 0.01m)
                        throw new BusinessException(
                            $"Bài '{b.TenBaiKiemTra}': tổng điểm tối đa tiêu chí = {tongDiem:0.##} phải bằng 10 (thang điểm 10 của bài).");
                }
            }

            /* =====================================================
               ✅ MỚI R2: Tổng bài trong MỖI NHÓM = 100%
               (KHÔNG cộng QT+CK=100, mà QT riêng=100, CK riêng=100)
               ===================================================== */
            if (tongQT <= 0)
                throw new BusinessException("Nhóm QUÁ TRÌNH phải có ít nhất 1 bài kiểm tra với tỉ lệ > 0%.");
            if (tongCK <= 0)
                throw new BusinessException("Nhóm THI CUỐI KỲ phải có ít nhất 1 bài kiểm tra với tỉ lệ > 0%.");

            if (Math.Abs(tongQT - 100m) > 0.01m)
                throw new BusinessException(
                    $"Tổng tỉ lệ các bài trong nhóm QUÁ TRÌNH phải bằng 100% — hiện tại: {tongQT:0.##}%.");

            if (Math.Abs(tongCK - 100m) > 0.01m)
                throw new BusinessException(
                    $"Tổng tỉ lệ các bài trong nhóm THI CUỐI KỲ phải bằng 100% — hiện tại: {tongCK:0.##}%.");

            /* Gán thứ tự */
            int i = 1;
            foreach (var b in dto.BaiKiemTra)
            {
                b.ThuTu = i++;
                int j = 1;
                if (b.TieuChi != null) foreach (var tc in b.TieuChi) tc.ThuTu = j++;
            }

            _repo.LuuTemplate(dto);
        }
    }
}