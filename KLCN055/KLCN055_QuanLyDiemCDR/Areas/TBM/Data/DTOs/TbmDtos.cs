using System;
using System.Collections.Generic;

namespace KLCN055_QuanLyDiemCDR.Areas.TBM.Data.DTOs
{
    public class HocPhanTBMDto
    {
        public int HocPhanId { get; set; }
        public string MaHocPhan { get; set; }
        public string MaTuQuan { get; set; }
        public string TenMonHoc { get; set; }
        public string KhoiKienThuc { get; set; }
        public int? SoTinChi { get; set; }
        public string LoaiHP { get; set; }
        public bool LaHocPhanCotLoi { get; set; }
        public int? ThuTu { get; set; }
        public string MaCTDT { get; set; }
        public string TenCTDT { get; set; }
        public string TenBoMon { get; set; }
    }

    public class CLODto
    {
        public string MaCLO { get; set; }
        public string MoTa { get; set; }
        public int? MucNangLuc { get; set; }
        public int? NguongDatPhanTram { get; set; }
        public string CacPLO { get; set; }
    }

    public class ChiTietHocPhanDto
    {
        public string MaHocPhan { get; set; }
        public string MaTuQuan { get; set; }
        public string TenMonHoc { get; set; }
        public string KhoiKienThuc { get; set; }
        public int? SoTinChi { get; set; }
        public string LoaiHP { get; set; }
        public bool LaHocPhanCotLoi { get; set; }
        public string MaCTDT { get; set; }
        public string TenCTDT { get; set; }
        public string TenKhoa { get; set; }
        public string MaTranJson { get; set; }
        public List<CLODto> DsCLO { get; set; }
    }

    public class SuaHocPhanModel
    {
        public string MaHocPhan { get; set; }
        public string TenMonHoc { get; set; }
        public string MaTuQuan { get; set; }
        public string KhoiKienThuc { get; set; }
        public int? SoTinChi { get; set; }
        public string LoaiHP { get; set; }
        public bool LaHocPhanCotLoi { get; set; }
        public string MaTranJson { get; set; }
    }

    public class HocPhanFullDto
    {
        public int HocPhanId { get; set; }
        public string MaHocPhan { get; set; }
        public string MaTuQuan { get; set; }
        public string TenMonHoc { get; set; }
        public string KhoiKienThuc { get; set; }
        public string LoaiHP { get; set; }
        public string TenBoMon { get; set; }
        public string MaCTDT { get; set; }
        public string TenCTDT { get; set; }
        public string KhoaQuanLy { get; set; }
        public int? SoTinChi { get; set; }
        public int? SoTinChiLT { get; set; }
        public int? SoTinChiTH { get; set; }
        public int? ThuTu { get; set; }
        public int? BoMonId { get; set; }
        public int? KhoaQuanLyMonHocId { get; set; }
        public bool LaHocPhanCotLoi { get; set; }
        public string TrangThaiYeCau { get; set; }
        public string TenCNHP { get; set; }
        public int? GiangVienChuNhiemId { get; set; }
    }

    public class MaTranFullDto
    {
        public int STT { get; set; }
        public string MaHocPhan { get; set; }
        public string MaTuQuan { get; set; }
        public string TenMonHoc { get; set; }
        public string KhoiKienThuc { get; set; }
        public string LoaiHP { get; set; }
        public int? SoTinChi { get; set; }
        public string PLO1 { get; set; }
        public string PLO2 { get; set; }
        public string PLO3 { get; set; }
        public string PLO4 { get; set; }
        public string PLO5 { get; set; }
        public string PLO6 { get; set; }
        public string PLO7 { get; set; }
        public string PLO8 { get; set; }
        public string PLO9 { get; set; }
    }

    public class CTDTDto
    {
        public int CTDTId { get; set; }
        public string MaCTDT { get; set; }
        public string TenCTDT { get; set; }
        public string KhoaApDung { get; set; }
        public string KhoaQuanLy { get; set; }
        public int NamBanHanh { get; set; }
        public int SoPLO { get; set; }
        public int SoHocPhan { get; set; }
        public bool DaKhoa { get; set; }
    }

    public class KhoaDto
    {
        public string MaKhoa { get; set; }
        public string TenKhoa { get; set; }
    }

    public class BoMonDto
    {
        public int BoMonId { get; set; }
        public string MaBoMon { get; set; }
        public string TenBoMon { get; set; }
    }

    public class LopHPDto
    {
        public int LopHocPhanId { get; set; }
        public string MaLopHP { get; set; }
        public string TenMonHoc { get; set; }
        public int? HocKy { get; set; }
        public string NamHoc { get; set; }
    }

    public class CLOThongKeDto
    {
        public int CLOId { get; set; }
        public string MaCLO { get; set; }
        public string MoTa { get; set; }
        public string KetLuan { get; set; }
        public int? NguongDatPhanTram { get; set; }
        public int? TongSV { get; set; }
        public int? SoSVDat { get; set; }
        public decimal? TyLeDat { get; set; }
    }

    public class HocPhanCNHPDto
    {
        public int HocPhanId { get; set; }
        public string MaHocPhan { get; set; }
        public string TenMonHoc { get; set; }
        public string CNHP_HoTen { get; set; }
        public int? SoTinChi { get; set; }
        public int? CNHP_GiangVienId { get; set; }
    }

    public class GVPhanCongDto
    {
        public int GiangVienId { get; set; }
        public string HoTen { get; set; }
        public string BoMon { get; set; }
        public bool LaCNHP { get; set; }
    }

    public class GiangVienDto
    {
        public int GiangVienId { get; set; }
        public string HoTen { get; set; }
        public string BoMon { get; set; }
        public string TenBoMon { get; set; }
    }

    public class YeCauDto
    {
        public int YeCauId { get; set; }
        public int HocPhanId { get; set; }
        public string MaHocPhan { get; set; }
        public string TenMonHoc { get; set; }
        public string TenBoMon { get; set; }
        public string NguoiYeCau { get; set; }
        public string MoTaYeCau { get; set; }
        public string TrangThai { get; set; }
        public string JsonDeXuat { get; set; }
        public string JsonMaTranPLO { get; set; }
        public string LyDoTuChoi { get; set; }
        public string NguoiXuLy { get; set; }
        public DateTime? NgayTao { get; set; }
        public DateTime? NgayXuLy { get; set; }
    }

    public class CTDTBoMonDto
    {
        public int CTDTId { get; set; }
        public string MaCTDT { get; set; }
        public string TenCTDT { get; set; }
        public int NamBanHanh { get; set; }
        public string KhoaQuanLy { get; set; }
        public int SoMonCuaBoMon { get; set; }
        public int TongSoMon { get; set; }
    }

    public class PLODto
    {
        public int PLOId { get; set; }
        public string MaPLO { get; set; }
        public string NoiDungPLO { get; set; }
        public string MucDoNangLuc_CuNhan { get; set; }
        public string MucDoNangLuc_KySu { get; set; }
        public int? ThuTu { get; set; }
        public string MaCTDT { get; set; }
        public string TenCTDT { get; set; }
    }

    public class CLOFullDto
    {
        public int CLOId { get; set; }
        public string MaCLO { get; set; }
        public string MoTa { get; set; }
        public int? MucNangLuc { get; set; }
        public string MucDoNangLuc_CuNhan { get; set; }
        public string MucDoNangLuc_KySu { get; set; }
        public int? NguongDatPhanTram { get; set; }
        public string MaHocPhan { get; set; }
        public string TenMonHoc { get; set; }
        public string MaCTDT { get; set; }
    }

    public class CLOPLODto
    {
        public int CLOId { get; set; }
        public int PLOId { get; set; }
        public string MaCLO { get; set; }
        public string MaHocPhan { get; set; }
        public string TenMonHoc { get; set; }
        public string MaPLO { get; set; }
    }

    public class DeCuongDuyetDto
    {
        public string MaHocPhan { get; set; }
        public string TenMonHoc { get; set; }
        public string TrangThai { get; set; }
        public int? LanPheDuyet { get; set; }
        public string CNHPLap { get; set; }
        public string NguoiDuyet { get; set; }
        public DateTime? NgayDuyet { get; set; }
        public string LyDoTuChoi { get; set; }
        public int DeCuongId { get; set; }
        public string MaCTDT { get; set; }
        public string TenCTDT { get; set; }

    }

    public class LopKyDuyetDto
    {
        public int LopHocPhanId { get; set; }
        public string MaLopHP { get; set; }
        public string TenMonHoc { get; set; }
        public int TrangThaiDuyetDiem { get; set; }
    }

    public class LichSuKyDuyetDto
    {
        public int Buoc { get; set; }
        public string HanhDong { get; set; }
        public string GhiChu { get; set; }
        public DateTime? NgayThucHien { get; set; }
        public string HoTen { get; set; }
    }

    public class BaoCaoCLODto
    {
        public string MaCLO { get; set; }
        public string MoTa { get; set; }
        public int? NguongDatPhanTram { get; set; }
        public int? TongSV { get; set; }
        public int? SoSVDat { get; set; }
        public decimal? TyLeDat { get; set; }
        public string KetLuan { get; set; }
    }

    public class BaoCaoCDRDto
    {
        public string MaSV { get; set; }
        public string HoLot { get; set; }
        public string Ten { get; set; }
        public decimal? DiemQuaTrinh { get; set; }
        public decimal? DiemCuoiKy { get; set; }
        public decimal? DiemGPATongKet { get; set; }
        public string KetQuaDatCDR { get; set; }
    }

    public class BaoCaoCDRTomTat
    {
        public int TongSV { get; set; }
        public int? SoSVDat { get; set; }
        public decimal? GPATrungBinh { get; set; }
    }
    public class CLOMaTranDto
    {
        public int CLOId { get; set; }
        public string MaCLO { get; set; }
        public string MoTa { get; set; }
        public int? MucNangLuc { get; set; }
        public string KyHieuMaTran { get; set; }
        public int? NguongDatPhanTram { get; set; }
        public string AnhXaPLO { get; set; }
        public int SoTieuChiDangDung { get; set; }
    }
    public class DeCuongChiTietDto
    {
        public System.Data.DataTable ThongTin { get; set; }
        public System.Data.DataTable MucTieu { get; set; }
        public System.Data.DataTable CLO { get; set; }
        public System.Data.DataTable Chuong { get; set; }
        public System.Data.DataTable PhuongPhap { get; set; }
        public System.Data.DataTable TaiLieu { get; set; }
        public System.Data.DataTable DanhGia { get; set; }
        public System.Data.DataTable LichSu { get; set; }
        public bool CoDeCuong { get { return ThongTin != null && ThongTin.Rows.Count > 0; } }
    }
    public class DeCuongBCNDto
    {
        public int DeCuongId { get; set; }
        public string MaHocPhan { get; set; }
        public string TenMonHoc { get; set; }
        public string TrangThai { get; set; }
        public int? LanPheDuyet { get; set; }
        public string NguoiLap { get; set; }
        public string TBMDuyet { get; set; }
        public DateTime? NgayDuyet { get; set; }
        public string GhiChuTuChoi { get; set; }
    }
    public class DiemChiTietDto
    {
        public string MaSV { get; set; }
        public string HoLot { get; set; }
        public string Ten { get; set; }
        public decimal? DiemQuaTrinh { get; set; }
        public decimal? DiemCuoiKy { get; set; }
        public decimal? DiemTongKet { get; set; }
        public decimal? GPATichLuy { get; set; }
        public string KetQuaDatCDR { get; set; }
        public string KetQua { get; set; }
    }
    public class LopCongBoDto
    {
        public int LopHocPhanId { get; set; }
        public string MaLopHP { get; set; }
        public string TenMonHoc { get; set; }
        public int TrangThaiDuyetDiem { get; set; }
        public string GVGui { get; set; }
        public string TBMKy { get; set; }
    }

    public class CanhBaoDuyetDto
    {
        public int SoDeCuong { get; set; }
        public int SoYeuCauSua { get; set; }
        public int SoLopDiem { get; set; }
        public int TongSo { get { return SoDeCuong + SoYeuCauSua + SoLopDiem; } }
    }
    /* ================= IMPORT LOP HOC PHAN TU EXCEL ================= */

    public class ImportQuyenDto
    {
        public int? BoMonId { get; set; }
        public bool AdminOrBCN { get; set; }
    }

    public class ImportHocKyDto
    {
        public int HocKyId { get; set; }
        public string TenHocKy { get; set; }
    }

    /* 1 dòng trong file Excel khoa gửi xuống */
    public class LopHocPhanImportDto
    {
        public string MaLopHP { get; set; }
        public string MaHocPhan { get; set; }
        public string TenMonHoc { get; set; }
        public string MaGVDuKien { get; set; }
        public string TenGVDuKien { get; set; }
        public int? SiSo { get; set; }
        public string Phong { get; set; }
        public string LopDuKien { get; set; }   // tên lớp sinh viên (VD 16DHTH12): 2 số đầu là khóa, phải trùng khóa CTĐT
        /* Cột phụ (để trống = không kiểm tra): so với học phần trong CTĐT */
        public string SoTinChi { get; set; }
        public string SoTietLT { get; set; }    // = TC lý thuyết x 15
        public string SoTietTH { get; set; }    // = TC thực hành x 30
        public string KhoaChuQuan { get; set; }

        /* Web tự gắn thêm khi preview */
        public int? GiangVienId { get; set; }
        public string TenGVHeThong { get; set; }
        public string TrangThai { get; set; }
        public string GhiChu { get; set; }
    }

    public class ImportPreviewSummaryDto
    {
        public int TongDongTrongFile { get; set; }
        public int SoDongHopLe { get; set; }     // sẽ tạo lớp (kể cả chưa khớp giảng viên)
        public int SoDongThieuGV { get; set; }
        public int SoDongBoQua { get; set; }     // không đạt ràng buộc (mã HP, khóa, tên môn, số TC/tiết, khoa...)
        public int SoDongTrungMa { get; set; }
    }

    public class ImportPreviewDto
    {
        public List<LopHocPhanImportDto> Rows { get; set; }
        public ImportPreviewSummaryDto Summary { get; set; }
    }

    public class GiangVienMapDto
    {
        public int GiangVienId { get; set; }
        public string TaiKhoan { get; set; }
        public string HoTen { get; set; }
        public string HoTenChuan { get; set; }
    }

    public class ImportKetQuaChiTietDto
    {
        public string MaLopHP { get; set; }
        public string MaHocPhan { get; set; }
        public string TenMonHoc { get; set; }
        public string TenGV { get; set; }
        public string TrangThai { get; set; }
        public string GhiChu { get; set; }
        public string TenGVHeThong { get; set; }
    }

    public class ImportKetQuaDto
    {
        public int TongDongTrongFile { get; set; }
        public int SoDongHopLe { get; set; }
        public int SoDongBoQua { get; set; }
        public int SoLopDaTao { get; set; }
        public int SoGVPhanCong { get; set; }
        public int SoLoi { get; set; }
        public List<ImportKetQuaChiTietDto> Details { get; set; }
    }

    public class ImportCTDTDto
    {
        public string MaCTDT { get; set; }
        public string TenCTDT { get; set; }
        public int NamBanHanh { get; set; }
        public int SoMon { get; set; }
    }
}
