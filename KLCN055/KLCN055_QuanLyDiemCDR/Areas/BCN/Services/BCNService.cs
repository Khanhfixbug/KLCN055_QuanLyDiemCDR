using System.Collections.Generic;
using System.Data;
using System.Linq;
using KLCN055_QuanLyDiemCDR.Areas.BCN.Data;
using KLCN055_QuanLyDiemCDR.Areas.BCN.Data.Repositories;
using KLCN055_QuanLyDiemCDR.Areas.TBM.Data.DTOs;
using KLCN055_QuanLyDiemCDR.Areas.TBM.Data.Repositories;
using KLCN055_QuanLyDiemCDR.Areas.TBM.Services;

namespace KLCN055_QuanLyDiemCDR.Areas.BCN.Services
{
    public class BCNService
    {
        private readonly BCNRepository _r = new BCNRepository();
        private readonly CTDTService _ctdt = new CTDTService();
        private readonly HocPhanRepository _hp = new HocPhanRepository();

        public List<CTDTDto> LayCTDT_CuaKhoa(int nd) { return _r.LayCTDT_CuaKhoa(nd); }
        public List<BoMonDto> LayDanhSachBoMon() { return _ctdt.LayDanhSachBoMon(); }
        public List<KhoaDto> LayDanhSachKhoa() { return _ctdt.LayDanhSachKhoa(); }
        public List<HocPhanFullDto> LayDanhSachHocPhan(int nd, string maCTDT, int? boMonId, string ten, bool cotLoi)
        { return _hp.LayDanhSachFull(nd, maCTDT, boMonId, ten, cotLoi); }
        public List<MaTranFullDto> LayMaTran(string maCTDT) { return _hp.LayMaTranFull(maCTDT); }

        public void ThemCTDT(int nd, string ma, string ten, string ka, int nam, string mk, int soPLO) { _r.ThemCTDT(nd, ma, ten, ka, nam, mk, soPLO); }
        public void XoaCTDT(int nd, string ma) { _r.XoaCTDT(nd, ma); }
        public void KhoaMoCTDT(int nd, string ma, bool khoa) { _r.KhoaMoCTDT(nd, ma, khoa); }

        public void ThemHocPhan(int nd, string maCTDT, int thuTu, string maHP, string maTQ, string ten,
            string khoi, int tc, string loai, bool cotLoi, int? boMonId, int? lt, int? th)
        { _r.ThemHocPhan(nd, maCTDT, thuTu, maHP, maTQ, ten, khoi, tc, loai, cotLoi, boMonId, lt, th, _r.LayMaKhoa(nd)); }

        public void SuaHocPhan(int nd, string maHP, string ten, string khoi, int? tc, int? lt, int? th, string loai, bool? cotLoi, int? boMonId, string maCTDT = null)
        { _r.SuaHocPhan(nd, maHP, ten, khoi, tc, lt, th, loai, cotLoi, boMonId, maCTDT); }

        public void XoaHocPhan(int nd, string maHP, string maCTDT = null) { _r.XoaHocPhan(nd, maHP, maCTDT); }
        public void PhanBoMon(int nd, string maHP, int? boMonId, string maCTDT = null) { _r.PhanBoMon(nd, maHP, boMonId, maCTDT); }
        public void LuuCellPLO(int nd, string maHP, string maPLO, string kyHieu, string maCTDT = null) { _r.LuuCellPLO(nd, maHP, maPLO, kyHieu, maCTDT); }
        public DataTable NhapJson(int nd, string maCTDT, string json) { return _r.NhapJson(nd, maCTDT, json); }

        public List<CLOMaTranDto> LayCLO_CuaHocPhan(string maHP, string maCTDT = null) { return _r.LayCLO_CuaHocPhan(maHP, maCTDT); }
        public void SinhCLOTuMaTran(int nd, string maHP, string maCTDT = null) { _r.SinhCLOTuMaTran(nd, maHP, maCTDT); }

        public List<YeCauDto> LayYeCauChoDuyet(int nd, bool chiChoDuyet) { return _r.LayYeCauChoDuyet(nd, chiChoDuyet); }
        public void PheDuyet(int yc, int nd, string ghiChu) { _r.PheDuyet(yc, nd, ghiChu); }
        public void TuChoi(int yc, int nd, string lyDo) { _r.TuChoi(yc, nd, lyDo); }

        public List<PLOBCNDto> LayDanhSachPLO(int nd, int? ctdtId) { return _r.LayDanhSachPLO(nd, ctdtId); }
        public void LuuPLO(int nd, int ploId, string noiDung, string mucCN, string mucKS, int? thuTu)
        {
            if (!_r.LayDanhSachPLO(nd, null).Any(p => p.PLOId == ploId))
                throw new System.Exception("PLO không tồn tại hoặc không thuộc khoa của bạn.");
            _r.CapNhatPLO(ploId, string.IsNullOrWhiteSpace(noiDung) ? null : noiDung.Trim(), mucCN, mucKS, thuTu);
        }
    }
}