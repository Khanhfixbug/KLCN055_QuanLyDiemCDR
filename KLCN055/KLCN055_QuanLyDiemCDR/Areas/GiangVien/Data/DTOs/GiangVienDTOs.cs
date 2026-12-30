using System;
using System.Collections.Generic;

namespace KLCN055_QuanLyDiemCDR.Areas.GiangVien.Data.DTOs
{
    /* ---------- Danh sách lớp của GV (màn "Lớp học phần tôi phụ trách") ---------- */
    public class GVLopHocPhanDTO
    {
        public int LopHocPhanId { get; set; }
        public string MaLopHP { get; set; }
        public string TenMonHoc { get; set; }
        public int SoTinChi { get; set; }
        public string HocKyNamHoc { get; set; }
        public int SiSo { get; set; }
        public string TrangThaiCauTruc { get; set; }      // Draft/Locked/ChoDuyet/DaDuyet/TuChoi
        public int TrangThaiDuyetDiem { get; set; }       // 0..4
        /* ✅ MỚI: phục vụ view UNION vw_LopHP_ToiPhuTrach khi bật tính năng
           "CNHP thấy lớp của môn mình dù không đứng lớp" */
        public string Nguon { get; set; } = "DayLop";     // DayLop | CNHPMon
        public bool LaChuNhiemHocPhan { get; set; }

        public bool ChoPhepNhapDiem => TrangThaiCauTruc == "DaDuyet" && TrangThaiDuyetDiem == 0;
    }

    /* ---------- Tiêu chí trong lưới nhập điểm ---------- */
    public class TieuChiDiemDTO
    {
        public int TieuChiId { get; set; }
        public string TenTieuChi { get; set; }
        public decimal DiemToiDa { get; set; }
        public string MaCLO { get; set; }
        public int NguongDatPhanTram { get; set; } = 40;
        public int? MucNangLuc { get; set; }
        public int? TieuChiMauId { get; set; }
        public string Nguon { get; set; }
    }

    /* ---------- Cấu trúc điểm của lớp (header lưới nhập điểm) ---------- */
    public class CauTrucDiemDTO
    {
        public int BaiKiemTraId { get; set; }
        public string TenBaiKiemTra { get; set; }
        public string LoaiBaiKiemTra { get; set; }
        public decimal TiLePhanTram { get; set; }
        public DateTime? HanNopDiem { get; set; }
        public string TenNhom { get; set; }               // ✅ MỚI: QUÁ TRÌNH / THI CUỐI KỲ (BaiKiemTra.NhomDanhGiaId)
        public bool ThiTapTrung { get; set; }             // bài cuối kỳ của đợt thi tập trung: điểm do BCN công bố, GV không nhập tay
        /// <summary>% của bài trên điểm học phần. CSDL này lưu TiLePhanTram của bài đã là % trên học phần (không nhân tỉ lệ nhóm).</summary>
        public decimal TrongSoHieuDung => TiLePhanTram;
        public List<TieuChiDiemDTO> TieuChi { get; set; } = new List<TieuChiDiemDTO>();
    }

    public class SinhVienLopDTO
    {
        public int SinhVienId { get; set; }
        public string MaSV { get; set; }
        public string HoTen { get; set; }
    }

    public class DiemThanhPhanDTO
    {
        public int TieuChiId { get; set; }
        public decimal? DiemDat { get; set; }
    }

    /* =========================================================
       ✅ SỬA LỚN: DiemGPA mới CHỈ còn (SinhVienId, LopHocPhanId, DiemGPATongKet).
       Điểm 2 nhóm + điểm chữ lấy từ v_TinhDiemTongKet_LopHP.
       ========================================================= */
    public class DiemGPADTO
    {
        public decimal? DiemQuaTrinh { get; set; }        // nhóm QT (he10)
        public decimal? DiemCuoiKy { get; set; }          // nhóm CK (he10)
        public decimal? DiemGPATongKet { get; set; }      // DiemGPA.DiemGPATongKet / view
        public string DiemChu { get; set; }               // A/B/C/D/F tính từ view
    }

    public class DiemSVDTO
    {
        public int SinhVienId { get; set; }
        public List<DiemThanhPhanDTO> ChiTiet { get; set; } = new List<DiemThanhPhanDTO>();
        public DiemGPADTO GPA { get; set; }
    }

    public class BangDiemLopDTO
    {
        public int LopHocPhanId { get; set; }
        public List<CauTrucDiemDTO> CauTruc { get; set; } = new List<CauTrucDiemDTO>();
        public List<SinhVienLopDTO> SinhViens { get; set; } = new List<SinhVienLopDTO>();
        public List<DiemSVDTO> DS { get; set; } = new List<DiemSVDTO>();
        public List<CLOSimpleDTO> DanhSachCLO { get; set; } = new List<CLOSimpleDTO>();
    }

    public class LuuDiemRequest
    {
        public int LopHocPhanId { get; set; }
        public int SinhVienId { get; set; }
        public List<DiemThanhPhanDTO> DiemThanhPhan { get; set; } = new List<DiemThanhPhanDTO>();
    }

    /* ---------- ✅ KẾT QUẢ CLO TỰ ĐỘNG (03B + 5B) ---------- */
    public class KetQuaCLO_SV_DTO
    {
        public int SinhVienId; public string MaSV, HoTen;
        public int CLOId; public string MaCLO;
        public decimal? DiemCLO;            // thang 10, tự tính
        public bool Dat;                    // >= ngưỡng
        public int NguongDatPhanTram;
    }
    public class KetQuaTongKetDTO
    {
        public int SinhVienId; public string MaSV, HoTen;
        public decimal? GPATichLuy; public string KetQuaDatCDR;
    }
    public class KetQuaCLOLopDTO
    {
        public List<KetQuaCLO_SV_DTO> CLO { get; set; } = new List<KetQuaCLO_SV_DTO>();
        public List<KetQuaTongKetDTO> TongKet { get; set; } = new List<KetQuaTongKetDTO>();
    }
    public class ThongKeCLO_DTO
    {
        public int CLOId; public string MaCLO; public int NguongDatPhanTram;
        public int TongSV, SoSVDat; public decimal TyLeDat; public string KetLuan;
    }

    public class CLOSimpleDTO
    {
        public int CLOId;
        public string MaCLO;
        public string MaPLO { get; set; }      // các PLO CLO ánh xạ (CLO_PLO), nối bằng dấu phẩy, dùng khi xuất Excel
        public string MoTa { get; set; }
        public int? MucNangLuc { get; set; }
        public string MucDo { get; set; }      // ký hiệu mức độ năng lực của CLO từ ma trận (VD P3, C3, A1)
    }
    public class TieuChiRequest
    {
        public int? TieuChiId { get; set; }
        public int BaiKiemTraId { get; set; }
        public string TenTieuChi { get; set; }
        public decimal DiemToiDa { get; set; }
        public int? CLOId { get; set; }
        public int? MucNangLuc { get; set; }
    }
}