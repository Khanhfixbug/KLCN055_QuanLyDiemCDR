using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace KLCN055_QuanLyDiemCDR.Areas.SinhVien.Data
{
    public class ChiTietCDRViewModel
    {
        public string MaCLO { get; set; }
        public string MoTaCLO { get; set; }
        public string DanhSachPLO { get; set; }
        public int? MucNangLuc { get; set; }

        public decimal? DiemTrungBinhCLO { get; set; }
        public string KetQua { get; set; }

        public int NguongDatPhanTram { get; set; } = 40;

        public decimal NguongHe10 => NguongDatPhanTram / 10m;

        public bool Dat => string.Equals(KetQua, "ĐẠT", StringComparison.OrdinalIgnoreCase);
    }
}