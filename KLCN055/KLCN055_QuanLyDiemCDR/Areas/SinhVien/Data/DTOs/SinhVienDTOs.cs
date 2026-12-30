using System;
using System.Collections.Generic;

namespace KLCN055_QuanLyDiemCDR.Areas.SinhVien.Data.DTOs
{
    public class SVThongTinDTO
    {
        public int SinhVienId { get; set; }
        public string MaSV { get; set; }
        public string HoTen { get; set; }
        public string LopSinhHoat { get; set; }
        public string Email { get; set; }
        public string MaKhoaDaoTao { get; set; }
    }

    public class SVLopHocPhanDTO
    {
        public int LopHocPhanId { get; set; }
        public string MaLopHP { get; set; }
        public string MaHocPhan { get; set; }
        public string TenMonHoc { get; set; }
        public int SoTinChi { get; set; }
        public string HocKyNamHoc { get; set; }
        public int TrangThaiDuyetDiem { get; set; }       // 0..4
        public bool DaCongBo => TrangThaiDuyetDiem == 4;
        public decimal? DiemGPATongKet { get; set; }
        public string KetQuaDatCDR { get; set; }
    }

    public class SVBaiDiemDTO
    {
        public int BaiKiemTraId { get; set; }
        public string TenBaiKiemTra { get; set; }
        public string LoaiBaiKiemTra { get; set; }
        public decimal TyLePhanTram { get; set; }
        public decimal? DiemDat { get; set; }
        public decimal? DiemToiDa { get; set; }
        public decimal? DiemHe10 { get; set; }
    }

    public class SVCLODTO
    {
        public int CLOId { get; set; }
        public string MaCLO { get; set; }
        public string MoTa { get; set; }
        public int NguongDatPhanTram { get; set; }        // ngưỡng % riêng từng CLO
        public decimal? DiemTBHe10 { get; set; }
        public bool Dat { get; set; }
    }

    /* =========================================================
       ✅ SỬA LỚN: bỏ 3 cột chuyên cần/BT nhóm/BT cá nhân (đã DROP khỏi DiemGPA),
       thay bằng điểm 2 nhóm + điểm chữ từ v_TinhDiemTongKet_LopHP
       ========================================================= */
    public class SVBangDiemDTO
    {
        public int LopHocPhanId { get; set; }
        public string MaLopHP { get; set; }
        public string MaHocPhan { get; set; }
        public string TenMonHoc { get; set; }
        public int SoTinChi { get; set; }
        public string HocKyNamHoc { get; set; }
        public DateTime? NgayCongBo { get; set; }

        public decimal? DiemQuaTrinh { get; set; }        // thay DiemChuyenCan/DiemBaiTapNhom
        public decimal? DiemCuoiKy { get; set; }          // thay DiemBaiTapCaNhan
        public decimal? DiemGPATongKet { get; set; }
        public string DiemChu { get; set; }               // A/B/C/D/F

        public decimal? GPATichLuy { get; set; }
        public string KetQuaDatCDR { get; set; }
        public List<SVBaiDiemDTO> DSBaiDiem { get; set; } = new List<SVBaiDiemDTO>();
        public List<SVCLODTO> DSCLO { get; set; } = new List<SVCLODTO>();
    }
}