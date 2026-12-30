using System.Collections.Generic;
using KLCN055_QuanLyDiemCDR.Areas.TBM.Data.DTOs;
using KLCN055_QuanLyDiemCDR.Areas.TBM.Data.Repositories;

namespace KLCN055_QuanLyDiemCDR.Areas.TBM.Services
{
    public class CTDTService
    {
        private readonly CTDTRepository _r = new CTDTRepository();
        public List<CTDTDto> LayDanhSachCTDT() { return _r.LayDanhSachCTDT(); }
        public List<BoMonDto> LayDanhSachBoMon() { return _r.LayDanhSachBoMon(); }
        public List<KhoaDto> LayDanhSachKhoa() { return _r.LayDanhSachKhoa(); }
    }
}