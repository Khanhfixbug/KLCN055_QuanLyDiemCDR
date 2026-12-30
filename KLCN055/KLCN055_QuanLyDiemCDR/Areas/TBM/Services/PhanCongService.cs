using System.Collections.Generic;
using KLCN055_QuanLyDiemCDR.Areas.TBM.Data.DTOs;
using KLCN055_QuanLyDiemCDR.Areas.TBM.Data.Repositories;

namespace KLCN055_QuanLyDiemCDR.Areas.TBM.Services
{
    public class PhanCongService
    {
        private readonly PhanCongRepository _r = new PhanCongRepository();
        public HocPhanCNHPDto LayThongTinHP(int hp, int nd) { return _r.LayThongTinHP(hp, nd); }
        public List<GVPhanCongDto> LayGV_DaPhanCong(int hp, int nd) { return _r.LayGV_DaPhanCong(hp, nd); }
        public List<GVPhanCongDto> LayGV_TheoHocPhan(int hp) { return _r.LayGV_TheoHocPhan(hp); }
        public void GanCNHP(int hp, int? gv, int nd) { _r.GanCNHP(hp, gv, nd); }
    }
}