using System;
using System.Collections.Generic;

namespace KLCN055_QuanLyDiemCDR.Areas.CNHP.Data.DTOs
{
    /* =========================================================
       1. HỌC PHẦN & PHÂN CÔNG
       ========================================================= */
    public class HocPhanDTO
    {
        public int HocPhanId { get; set; }
        public int CTDTId { get; set; }
        public string MaHocPhan { get; set; }
        public string MaTuQuan { get; set; }
        public string TenMonHoc { get; set; }
        public string KhoiKienThuc { get; set; }
        public int SoTinChi { get; set; }
        public string LoaiHP { get; set; }
        public bool LaHocPhanCotLoi { get; set; }
        public int ThuTu { get; set; }
        public int? KhoaQuanLyMonHocId { get; set; }
        public string TenKhoaQuanLy { get; set; }
        public string TenChuNhiem { get; set; }

        // bổ sung cho View danh sách HP + phân quyền
        public string TenCTDT { get; set; }
        public string TenKhoa { get; set; }
        public int? GiangVienChuNhiemId { get; set; }
        public string TrangThaiDeCuong { get; set; }
        public int TongSoLop { get; set; }
        public int SoLopDaChotDiem { get; set; }
    }

    public class PhanCongLopDTO
    {
        public int LopHocPhanId { get; set; }
        public string MaLopHP { get; set; }
        public string Phong { get; set; }
        public string HocKyNamHoc { get; set; }
        public int SiSo { get; set; }
        public string TenGiangVien { get; set; }
        public string TenChuNhiem { get; set; }
        public string TrangThaiCauTruc { get; set; }
    }

    /* =========================================================
       2. ĐỀ CƯƠNG – CLO – MỤC TIÊU
       ========================================================= */
    public class CLODTO
    {
        public int CLOId { get; set; }
        public int HocPhanId { get; set; }
        public string MaCLO { get; set; }
        public string MoTa { get; set; }
        public string MoTaCLO
        {
            get => MoTa;
            set => MoTa = value;
        }
        public int? MucNangLuc { get; set; }
        public int NguongDatPhanTram { get; set; } = 40;
        public List<string> MaPLOs { get; set; } = new List<string>();
        public int? MucTieuId { get; set; }
        public string MaMucTieu { get; set; }
        public string MucDoPLO { get; set; }

        // Mức năng lực CNHP chọn theo ma trận TBM
        public string MucDoNangLuc_KySu { get; set; }
        public string MucDoNangLuc_CuNhan { get; set; }
        public int PLOId { get; set; }

        // Helper kiểm tra ngưỡng hợp lệ
        public bool NguongHopLe => NguongDatPhanTram >= 1 && NguongDatPhanTram <= 100;
        public bool CoMoTa => !string.IsNullOrWhiteSpace(MoTaCLO);
    }

    public class MucTieuDTO
    {
        public int MucTieuId { get; set; }
        public string MaMucTieu { get; set; }
        public string MoTa { get; set; }
        public string PLOLienQuan { get; set; }
        public int? MucNangLuc { get; set; }
    }

    public class ChuongDTO
    {
        public int ChuongId { get; set; }
        public int ThuTu { get; set; }
        public string TenChuong { get; set; }
        public int? SoTietLyThuyet { get; set; }
        public int? SoTietTH { get; set; }
        public int? SoGioTuHoc { get; set; }
        public string CLODapUng { get; set; }
        public string NoiDungChiTiet { get; set; }

        // Helper kiểm tra tên chương
        public bool CoTen => !string.IsNullOrWhiteSpace(TenChuong);
    }

    public class PhuongPhapDTO
    {
        public int PhuongPhapId { get; set; }
        public string TenPhuongPhap { get; set; }
        public string TenCachHoc { get; set; }
        public string CloKienThuc { get; set; }
        public string CloKyNangCaNhan { get; set; }
        public string CloNhom { get; set; }
        public string CloTuChu { get; set; }
    }

    public class TaiLieuDTO
    {
        public int TaiLieuId { get; set; }
        public int ThuTu { get; set; }
        public string TenTaiLieu { get; set; }
        public string LoaiTaiLieu { get; set; }
    }

    public class DeCuongDTO
    {
        public int DeCuongId { get; set; }
        public int HocPhanId { get; set; }
        public string TenHocPhan { get; set; }
        public string MaHocPhan { get; set; }
        public string MaTuQuan { get; set; }
        public string KhoiKienThuc { get; set; }
        public string LoaiHP { get; set; }
        public string TenTiengAnh { get; set; }
        public string DonViPhuTrach { get; set; }
        public int? SoTietLyThuyet { get; set; }
        public int? SoTietTH { get; set; }
        public int? SoGioTuHoc { get; set; }
        public string MoTaHocPhan { get; set; }
        public string HocPhanTienQuyet { get; set; }
        public int? ApDungTuHocKyId { get; set; }
        public int? ApDungTuHocKy { get; set; }
        public string TrangThai { get; set; }
        public int? NguoiLapId { get; set; }
        public string HocPhanSongHanh { get; set; }
        public string HocPhanHocTruoc { get; set; }
        public int? NguoiDuyetId { get; set; }
        public DateTime? NgayDuyet { get; set; }
        public string GhiChuTuChoi { get; set; }

        public int? SoTinChi { get; set; }
        public int? SoTinChiLyThuyet { get; set; }
        public int? SoTinChiThucHanh { get; set; }
        public string ApDungTuHocKyTen { get; set; }
        public List<CLODTO> CLOs { get; set; } = new List<CLODTO>();
        public List<MucTieuDTO> MucTieus { get; set; } = new List<MucTieuDTO>();
        public List<ChuongDTO> Chuongs { get; set; } = new List<ChuongDTO>();
        public List<PhuongPhapDTO> PhuongPhaps { get; set; } = new List<PhuongPhapDTO>();
        public List<TaiLieuDTO> TaiLieus { get; set; } = new List<TaiLieuDTO>();
        public string HinhThucGiangDay { get; set; }

        // Đổi sang int? để nhất quán với DeCuongXuatDTO
        public int LanPheDuyet { get; set; } = 1;

        // Helpers kiểm tra trạng thái
        public bool LaMoi => DeCuongId == 0;
        public bool DangChoDuyet =>
            "ChoDuyet".Equals(TrangThai, StringComparison.OrdinalIgnoreCase) ||
            "ChoDuyetBCN".Equals(TrangThai, StringComparison.OrdinalIgnoreCase);
        public bool DaChinhThuc =>
            "ChinhThuc".Equals(TrangThai, StringComparison.OrdinalIgnoreCase);
        public bool BiTuChoi =>
            "TuChoi".Equals(TrangThai, StringComparison.OrdinalIgnoreCase) ||
            "BCNTuChoi".Equals(TrangThai, StringComparison.OrdinalIgnoreCase);
        public bool DuocPhepSua =>
            string.IsNullOrEmpty(TrangThai) ||
            "DuThao".Equals(TrangThai, StringComparison.OrdinalIgnoreCase) ||
            BiTuChoi;
        public bool DuocPhepXuatWord =>
            "DaDuyet".Equals(TrangThai, StringComparison.OrdinalIgnoreCase) ||
            DaChinhThuc;
    }

    /* =========================================================
       3. TEMPLATE GỐC & TIÊU CHÍ RUBRIC
       ========================================================= */
    public class TemplateGocDTO
    {
        public int HocPhanId { get; set; }
        public string TenHocPhan { get; set; }
        public string HinhThucThiCuoiKy { get; set; }     // TaiLop / TracNghiem: theo đề cương chính thức gần nhất
        public bool CoDotThiChuaCongBo { get; set; }      // đang có đợt thi tập trung chưa công bố => không đổi hình thức thi
        public List<NhomDanhGiaDTO> NhomDanhGias { get; set; } = new List<NhomDanhGiaDTO>();
        public List<BaiKiemTraMauDTO> BaiKiemTra { get; set; } = new List<BaiKiemTraMauDTO>();
    }

    public class NhomDanhGiaDTO
    {
        public int NhomDanhGiaId { get; set; }
        public int HocPhanId { get; set; }
        public string MaLoaiNhom { get; set; }
        public string TenNhom { get; set; }
        public int ThuTu { get; set; }
        public decimal TyLePhanTram { get; set; }
    }

    public class BaiKiemTraMauDTO
    {
        public int BaiKiemTraMauId { get; set; }
        public string TenBaiKiemTra { get; set; }
        public string LoaiBaiKiemTra { get; set; }
        public decimal TyLePhanTram { get; set; }
        public int? ThuTu { get; set; }
        public string ThoiDiem { get; set; }
        public int? NhomDanhGiaId { get; set; }
        public string MaLoaiNhom { get; set; }
        public List<TieuChiMauDTO> TieuChi { get; set; } = new List<TieuChiMauDTO>();
    }

    public class TieuChiMauDTO
    {
        public int TieuChiMauId { get; set; }
        public string TenTieuChi { get; set; }
        public int? CLOId { get; set; }
        public string MaCLO { get; set; }
        public decimal DiemToiDa { get; set; }
        public int? ThuTu { get; set; }
        public int? MucNangLuc { get; set; }
    }

    /* =========================================================
       4. LỚP HỌC PHẦN & LỊCH SỬ DUYỆT
       ========================================================= */
    public class LopHocPhanDTO
    {
        public int LopHocPhanId { get; set; }
        public int HocPhanId { get; set; }
        public string MaLopHP { get; set; }
        public string TenMonHoc { get; set; }
        public string HocKyNamHoc { get; set; }
        public int SiSo { get; set; }
        public string TrangThaiCauTruc { get; set; }
        public string GhiChuTuChoi { get; set; }
        public int PhienBanCauTruc { get; set; }
        public int? NguoiGuiDuyetId { get; set; }
        public DateTime? NgayGuiDuyet { get; set; }
        public int? NguoiDuyetId { get; set; }
        public DateTime? NgayDuyet { get; set; }
        public string TenNguoiGui { get; set; }
        public string TenNguoiDuyet { get; set; }
        public int TrangThaiDuyetDiem { get; set; }
        public string MaHocPhan { get; set; }

        // Helpers kiểm tra trạng thái workflow 4 bước
        public bool ChuaChot => TrangThaiDuyetDiem == 0;
        public bool DaGuiCNHP => TrangThaiDuyetDiem == 1;
        public bool ChoTBMDuyet => TrangThaiDuyetDiem == 2;
        public bool ChoBCNCongBo => TrangThaiDuyetDiem == 3;
        public bool DaCongBo => TrangThaiDuyetDiem == 4;
        public bool BiTuChoiDiem => TrangThaiDuyetDiem == -1;
        public bool CoTheNhapDiem =>
            "DaDuyet".Equals(TrangThaiCauTruc, StringComparison.OrdinalIgnoreCase) &&
            ChuaChot;
    }

    public class LichSuDuyetCauTrucDTO
    {
        public int LichSuId { get; set; }
        public string HanhDong { get; set; }
        public string TenNguoi { get; set; }
        public string GhiChu { get; set; }
        public DateTime NgayThucHien { get; set; }
    }

    public class LichSuDuyetDeCuongDTO
    {
        public int LichSuId { get; set; }
        public string HanhDong { get; set; }
        public string TenNguoi { get; set; }
        public string GhiChu { get; set; }
        public DateTime NgayThucHien { get; set; }
    }

    /* =========================================================
       5. DTO XUẤT WORD (12 MỤC + PHỤ LỤC RUBRIC)
       ========================================================= */
    public class DeCuongXuatDTO
    {
        public string MaHocPhan, MaTuQuan, TenMonHoc, TenTiengAnh;
        public string KhoiKienThuc, LoaiHP, DonViPhuTrach;
        public string HocPhanTienQuyet, HocPhanHocTruoc, HocPhanSongHanh, MoTaHocPhan;
        public int? SoTinChi, SoTietLyThuyet, SoTietTH, SoGioTuHoc;
        public string HinhThucDanhGia { get; set; }
        public int? SoTinChiLyThuyet, SoTinChiThucHanh;

        public int LanPheDuyet { get; set; } = 1;

        public DateTime? NgayDuyet;
        public string TenKhoa, TenNganh, KhoaHoc;
        public string TenTBM, TenCNHP;
        public List<GiangVienLienHe> GiangViens { get; set; } = new List<GiangVienLienHe>();
        public List<MucTieuDTO> MucTieus { get; set; } = new List<MucTieuDTO>();
        public List<CLOXuatDTO> CLOs { get; set; } = new List<CLOXuatDTO>();
        public string CLOAll { get; set; }
        public List<ChuongXuatDTO> Chuongs = new List<ChuongXuatDTO>();
        public List<PhuongPhapXuatDTO> PhuongPhaps = new List<PhuongPhapXuatDTO>();
        public decimal TyLeQT, TyLeCK;

        public List<NhomDanhGiaXuatDTO> NhomDanhGias = new List<NhomDanhGiaXuatDTO>();
        public List<BaiXuatDTO> BaiKiemTraMau = new List<BaiXuatDTO>();
        public List<TaiLieuXuatDTO> TaiLieus = new List<TaiLieuXuatDTO>();
        public string HocKyApDung { get; set; }
        public string TenTruongKhoa { get; set; }
        public string HinhThucGiangDay { get; set; }
        public DateTime? NgayCapNhat { get; set; }

        // Property QUAN TRỌNG để Controller whitelist trạng thái xuất Word
        public string TrangThai { get; set; }

        // Helper kiểm tra whitelist xuất Word
        public bool DuocPhepXuatWord =>
            "DaDuyet".Equals(TrangThai, StringComparison.OrdinalIgnoreCase) ||
            "ChinhThuc".Equals(TrangThai, StringComparison.OrdinalIgnoreCase);

        // Nhãn phiên bản cho tên file Word
        public string NhanPhienBan =>
            LanPheDuyet <= 1 ? "Lan1" : $"Lan{LanPheDuyet}";
    }

    public class GiangVienLienHe
    {
        public string HoTen, Email, DonVi;
    }

    public class CLOXuatDTO
    {
        public string MaCLO, MoTa, MaMucTieu;
        public int MucNangLuc;
        public string MaPLOs { get; set; }
        public string MucDoPLO { get; set; }
    }

    public class ChuongXuatDTO
    {
        public string TenChuong, CLODapUng, NoiDungChiTiet;
        public int? SoTietLyThuyet, SoTietTH, SoGioTuHoc;
    }

    public class PhuongPhapXuatDTO
    {
        public string TenPhuongPhap, TenCachHoc;
        public string CloKienThuc, CloKyNangCaNhan, CloNhom, CloTuChu;
    }

    public class TaiLieuXuatDTO
    {
        public string TenTaiLieu, LoaiTaiLieu;
    }

    public class NhomDanhGiaXuatDTO
    {
        public string MaLoaiNhom;
        public string TenNhom;
        public decimal TyLePhanTram;
    }

    public class BaiXuatDTO
    {
        public string TenBaiKiemTra, ThoiDiem, MaRubric, CLOs;
        public decimal TiLePhanTram;
        public bool LaQuaTrinh;
        public string MaNhom, TenNhom;   // nhóm đánh giá chứa bài (QT, CK hoặc nhóm CNHP thêm)
        public decimal TyLeNhom;         // trọng số nhóm trên điểm học phần
        public List<TieuChiXuatDTO> TieuChi = new List<TieuChiXuatDTO>();
    }

    public class TieuChiXuatDTO
    {
        public string TenTieuChi, MaCLO;
        public int? MucNangLuc;
        public decimal DiemToiDa;
        public string MaPLOs { get; set; }
    }

    public class GiangVienGanDeCuongDTO
    {
        public int GiangVienId;
        public string HoTen, Email, BoMon;
        public bool DaGan;
        public bool NgoaiBoMon;
        public string LoaiGiangVien;
        public string DonViCongTac;
    }

    /* =========================================================
       6. MỚI: CÁC DTO ĐƠN GIẢN DÙNG CHUNG
       ========================================================= */

    /// <summary>
    /// DTO PLO đơn giản - dùng để truyền sang View dropdown, tránh kéo theo nhiều property của PLO gốc
    /// </summary>
    public class PloSimpleDTO
    {
        public int PLOId { get; set; }
        public string MaPLO { get; set; }
        public string MoTa { get; set; }
    }

    /// <summary>
    /// DTO thông báo chung (nếu dùng chung cho nhiều area)
    /// </summary>
    public class ThongBaoDTO
    {
        public int ThongBaoId { get; set; }
        public string LoaiThongBao { get; set; }
        public string NoiDung { get; set; }
        public DateTime NgayGui { get; set; }
        public bool DaDoc { get; set; }
        public int? DeCuongId { get; set; }
        public int? LopHocPhanId { get; set; }

        public string CssClass =>
            (LoaiThongBao == "DeCuongBiTuChoi" || LoaiThongBao == "DeCuongBiBCNTuChoi" || LoaiThongBao == "DiemBiTuChoiCongBo") ? "danger"
          : (LoaiThongBao == "DeCuongDaDuyet" || LoaiThongBao == "DeCuongChinhThuc"
             || LoaiThongBao == "CauTrucDaDuyet" || LoaiThongBao == "DiemDaCongBo") ? "success"
          : (LoaiThongBao == "NhacNhapDiem") ? "warning"
          : "info";

        public string MauVien =>
            CssClass == "danger" ? "#DC2626"
          : CssClass == "success" ? "#16A34A"
          : CssClass == "warning" ? "#D97706"
          : "#2563EB";

        public string NhanLoai =>
            LoaiThongBao == "DeCuongDaDuyet" ? "ĐỀ CƯƠNG ĐÃ DUYỆT"
          : LoaiThongBao == "DeCuongBiTuChoi" ? "ĐỀ CƯƠNG BỊ TỪ CHỐI"
          : LoaiThongBao == "DeCuongChinhThuc" ? "ĐỀ CƯƠNG CHÍNH THỨC"
          : LoaiThongBao == "DeCuongBiBCNTuChoi" ? "BCN TỪ CHỐI ĐỀ CƯƠNG"
          : LoaiThongBao == "NhacNhapDiem" ? "NHẮC NHẬP ĐIỂM"
          : LoaiThongBao == "CauTrucDaDuyet" ? "CẤU TRÚC ĐÃ DUYỆT"
          : LoaiThongBao == "DiemDaCongBo" ? "ĐIỂM ĐÃ CÔNG BỐ"
          : LoaiThongBao == "DiemBiTuChoiCongBo" ? "ĐIỂM BỊ TỪ CHỐI CÔNG BỐ"
          : LoaiThongBao == "GV_DaChotDiem" ? "GV ĐÃ CHỐT ĐIỂM"
          : LoaiThongBao == "YeuCauMoLaiNhapDiem" ? "YÊU CẦU MỞ LẠI"
          : "THÔNG BÁO";

        public string ThoiGianHienThi
        {
            get
            {
                var span = DateTime.Now - NgayGui;
                if (span.TotalMinutes < 1) return "Vừa xong";
                if (span.TotalMinutes < 60) return $"{(int)span.TotalMinutes} phút trước";
                if (span.TotalHours < 24) return $"{(int)span.TotalHours} giờ trước";
                if (span.TotalDays < 7) return $"{(int)span.TotalDays} ngày trước";
                return NgayGui.ToString("dd/MM/yyyy HH:mm");
            }
        }

        public class YeuCauMoLaiNhapDiemDTO
        {
            public int YeuCauId { get; set; }
            public int LopHocPhanId { get; set; }
            public string MaLopHP { get; set; }
            public string TenMonHoc { get; set; }
            public string HoTenGV { get; set; }
            public string LyDo { get; set; }
            public string LyDoTuChoi { get; set; }
            public DateTime NgayTao { get; set; }
            public int TrangThai { get; set; }   // 0: chờ | 1: đồng ý | 2: từ chối
        }
    }
}