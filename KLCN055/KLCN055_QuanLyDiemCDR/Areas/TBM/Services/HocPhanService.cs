using System.Collections.Generic;
using KLCN055_QuanLyDiemCDR.Areas.TBM.Data.DTOs;
using KLCN055_QuanLyDiemCDR.Areas.TBM.Data.Repositories;

namespace KLCN055_QuanLyDiemCDR.Areas.TBM.Services
{
    public class HocPhanService
    {
        private readonly HocPhanRepository _repo = new HocPhanRepository();
        public List<HocPhanTBMDto> LayDanhSach(int nd) { return _repo.LayDanhSach(nd); }
        public ChiTietHocPhanDto LayChiTiet(string ma) { return _repo.LayChiTiet(ma); }
        public void LuuHocPhan(int nd, SuaHocPhanModel m) { _repo.LuuHocPhan(nd, m); }
        public void LuuCLO(int nd, string ma, string c, string mt, int m, int ng, string[] p)
        { _repo.LuuCLO(nd, ma, c, mt, m, ng, p); }
        public List<HocPhanFullDto> LayDanhSachFull(int nd, string maCTDT, int? boMonId, string ten, bool cotLoi)
        { return _repo.LayDanhSachFull(nd, maCTDT, boMonId, ten, cotLoi); }
        public void LuuFull(int nd, bool isNew, string a, string b, string c, string d, string e, int f,
            int? g, int? h, string i, bool j, int k, int? l, string m)
        { _repo.LuuFull(nd, isNew, a, b, c, d, e, f, g, h, i, j, k, l, m); }
        public List<MaTranFullDto> LayMaTranFull(string maCTDT) { return _repo.LayMaTranFull(maCTDT); }
        public void LuuCellPLO(int nd, string a, string b, string c) { _repo.LuuCellPLO(nd, a, b, c); }
        public void XoaHocPhan(int nd, string ma) { _repo.XoaHocPhan(nd, ma); }
        public void GuiYeCauSua(int nd, string ma, string j1, string j2, string moTa, string maCTDT = null)
        { _repo.GuiYeCauSua(nd, ma, j1, j2, moTa, maCTDT); }
        public List<YeCauDto> LayYeCauCuaToi(int nd) { return _repo.LayYeCauCuaToi(nd); }
        public List<CTDTBoMonDto> LayCTDT_CoMonCuaBoMon(int nd) { return _repo.LayCTDT_CoMonCuaBoMon(nd); }
    }
}