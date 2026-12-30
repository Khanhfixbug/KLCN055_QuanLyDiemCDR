using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace KLCN055_QuanLyDiemCDR.Areas.SinhVien.Data
{
    public class DiemSinhVienViewModel
    {
        public int HocPhanId { get; set; }
        public int LopHocPhanId { get; set; }
        public string MaLopHP { get; set; }
        public string TenMonHoc { get; set; }
        public int? SoTinChi { get; set; }
        public string HocKy { get; set; }
        public string NamHoc { get; set; }
        public decimal? DiemQuaTrinh { get; set; }
        public decimal? DiemCuoiKy { get; set; }
        public string DiemChu { get; set; }          // A / B / C / D / F
        public decimal? DiemGPA { get; set; }

        /* Điểm tổng kết + tích lũy + trạng thái */
        public decimal? DiemGPATongKet { get; set; }
        public decimal? GPATichLuy { get; set; }
        public string KetQuaDatCDR { get; set; }
        public string KetLuanHocPhan { get; set; }  // Đậu/Rớt theo QĐ 5396 (cốt lõi: điểm tổng kết >= 4,0 và đạt mọi CLO)
        public bool DaCongBo { get; set; }
        public bool ChoDiemThi { get; set; }        // đã công bố điểm quá trình, điểm thi tập trung chưa công bố
    }
}