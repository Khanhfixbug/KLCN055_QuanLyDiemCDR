using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace KLCN055_QuanLyDiemCDR.Areas.BCN.Data
{
    public class PLOBCNDto
    {
        public int PLOId { get; set; }
        public int CTDTId { get; set; }
        public string TenCTDT { get; set; }
        public string MaPLO { get; set; }
        public string NoiDungPLO { get; set; }
        public string MucDoNangLuc_CuNhan { get; set; }
        public string MucDoNangLuc_KySu { get; set; }
        public int? ThuTu { get; set; }
    }
}
