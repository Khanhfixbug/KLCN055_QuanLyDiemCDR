using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using KLCN055_QuanLyDiemCDR.Data;
using KLCN055_QuanLyDiemCDR.Areas.TBM.Data.DTOs;

namespace KLCN055_QuanLyDiemCDR.Areas.TBM.Data.Repositories
{
    public class HocPhanRepository
    {
        private static object LayCot(DataRow r, params string[] tenCot)
        {
            foreach (var t in tenCot) if (r.Table.Columns.Contains(t)) return r[t];
            return DBNull.Value;
        }

        public List<HocPhanTBMDto> LayDanhSach(int nd)
        {
            var kq = new List<HocPhanTBMDto>();
            foreach (DataRow r in DbHelper.Proc("sp_TBM_DanhSachHocPhan", new SqlParameter("@NguoiDungId", nd)).Rows)
                kq.Add(new HocPhanTBMDto
                {
                    HocPhanId = Convert.ToInt32(r["HocPhanId"]),
                    MaHocPhan = DbHelper.S(r["MaHocPhan"]),
                    MaTuQuan = DbHelper.S(r["MaTuQuan"]),
                    TenMonHoc = DbHelper.S(r["TenMonHoc"]),
                    KhoiKienThuc = DbHelper.S(r["KhoiKienThuc"]),
                    SoTinChi = DbHelper.I(r["SoTinChi"]),
                    LoaiHP = DbHelper.S(r["LoaiHP"]),
                    LaHocPhanCotLoi = DbHelper.B(r["LaHocPhanCotLoi"]),
                    ThuTu = DbHelper.I(r["ThuTu"]),
                    MaCTDT = DbHelper.S(r["MaCTDT"]),
                    TenCTDT = DbHelper.S(r["TenCTDT"])
                });
            return kq;
        }

        public ChiTietHocPhanDto LayChiTiet(string maHP)
        {
            var ds = DbHelper.ProcDataSet("sp_TBM_ChiTietHocPhan", new SqlParameter("@MaHocPhan", maHP));
            if (ds.Tables[0].Rows.Count == 0) return null;
            var r = ds.Tables[0].Rows[0];
            var kq = new ChiTietHocPhanDto
            {
                MaHocPhan = DbHelper.S(r["MaHocPhan"]),
                MaTuQuan = DbHelper.S(r["MaTuQuan"]),
                TenMonHoc = DbHelper.S(r["TenMonHoc"]),
                KhoiKienThuc = DbHelper.S(r["KhoiKienThuc"]),
                SoTinChi = DbHelper.I(r["SoTinChi"]),
                LoaiHP = DbHelper.S(r["LoaiHP"]),
                LaHocPhanCotLoi = DbHelper.B(r["LaHocPhanCotLoi"]),
                MaCTDT = DbHelper.S(r["MaCTDT"]),
                TenCTDT = DbHelper.S(r["TenCTDT"]),
                TenKhoa = DbHelper.S(r["TenKhoa"]),
                MaTranJson = ds.Tables[1].Rows.Count > 0 ? ds.Tables[1].Rows[0][0].ToString() : "[]",
                DsCLO = new List<CLODto>()
            };
            foreach (DataRow c in ds.Tables[2].Rows)
                kq.DsCLO.Add(new CLODto
                {
                    MaCLO = DbHelper.S(c["MaCLO"]),
                    MoTa = DbHelper.S(c["MoTa"]),
                    MucNangLuc = DbHelper.I(c["MucNangLuc"]),
                    NguongDatPhanTram = DbHelper.I(c["NguongDatPhanTram"]),
                    CacPLO = DbHelper.S(c["CacPLO"])
                });
            return kq;
        }

        public void LuuHocPhan(int nd, SuaHocPhanModel m)
        {
            DbHelper.Exec("sp_TBM_SuaHocPhan",
                new SqlParameter("@NguoiDungId", nd),
                new SqlParameter("@MaHocPhan", m.MaHocPhan),
                new SqlParameter("@TenMonHoc", DbHelper.O(m.TenMonHoc)),
                new SqlParameter("@MaTuQuan", DbHelper.O(m.MaTuQuan)),
                new SqlParameter("@KhoiKienThuc", DbHelper.O(m.KhoiKienThuc)),
                new SqlParameter("@SoTinChi", DbHelper.O(m.SoTinChi)),
                new SqlParameter("@LoaiHP", DbHelper.O(m.LoaiHP)),
                new SqlParameter("@LaHocPhanCotLoi", m.LaHocPhanCotLoi));
            DbHelper.Exec("sp_TBM_CapNhatMaTranPLO",
                new SqlParameter("@NguoiDungId", nd),
                new SqlParameter("@MaHocPhan", m.MaHocPhan),
                new SqlParameter("@MaTranPLO", m.MaTranJson));
        }

        public void LuuCLO(int nd, string maHP, string maCLO, string moTa, int mucNL, int nguong, string[] plos)
        {
            string json = "[]";
            if (plos != null && plos.Length > 0) json = "[\"" + string.Join("\",\"", plos) + "\"]";
            DbHelper.Exec("sp_TBM_LuuCLO",
                new SqlParameter("@NguoiDungId", nd),
                new SqlParameter("@MaHocPhan", maHP),
                new SqlParameter("@MaCLO", maCLO),
                new SqlParameter("@MoTa", moTa),
                new SqlParameter("@MucNangLuc", mucNL),
                new SqlParameter("@NguongDat", nguong),
                new SqlParameter("@DanhSachPLO", json));
        }

        public List<HocPhanFullDto> LayDanhSachFull(int nd, string maCTDT, int? boMonId, string tenMonHoc, bool chiCotLoi)
        {
            var kq = new List<HocPhanFullDto>();
            var dt = DbHelper.Proc("sp_TBM_DanhSachHocPhanFull",
                new SqlParameter("@NguoiDungId", nd),
                new SqlParameter("@MaCTDT", DbHelper.O(maCTDT)),
                new SqlParameter("@BoMonId", DbHelper.O(boMonId)),
                new SqlParameter("@TenMonHoc", DbHelper.O(tenMonHoc)),
                new SqlParameter("@ChiCotLoi", chiCotLoi));
            foreach (DataRow r in dt.Rows)
                kq.Add(new HocPhanFullDto
                {
                    HocPhanId = Convert.ToInt32(r["HocPhanId"]),
                    MaHocPhan = DbHelper.S(r["MaHocPhan"]),
                    MaTuQuan = DbHelper.S(r["MaTuQuan"]),
                    TenMonHoc = DbHelper.S(r["TenMonHoc"]),
                    KhoiKienThuc = DbHelper.S(r["KhoiKienThuc"]),
                    SoTinChi = DbHelper.I(r["SoTinChi"]),
                    SoTinChiLT = DbHelper.I(LayCot(r, "SoTinChiLT", "SoTinChiLyThuyet")),
                    SoTinChiTH = DbHelper.I(LayCot(r, "SoTinChiTH", "SoTinChiThucHanh")),
                    LoaiHP = DbHelper.S(r["LoaiHP"]),
                    LaHocPhanCotLoi = DbHelper.B(r["LaHocPhanCotLoi"]),
                    ThuTu = DbHelper.I(r["ThuTu"]),
                    TenBoMon = DbHelper.S(LayCot(r, "TenBoMon")),
                    BoMonId = DbHelper.I(LayCot(r, "BoMonId")),
                    MaCTDT = DbHelper.S(r["MaCTDT"]),
                    TenCTDT = DbHelper.S(r["TenCTDT"]),
                    KhoaQuanLy = DbHelper.S(LayCot(r, "KhoaQuanLy", "TenKhoa")),
                    KhoaQuanLyMonHocId = DbHelper.I(LayCot(r, "KhoaQuanLyMonHocId")),
                    TenCNHP = DbHelper.S(LayCot(r, "TenCNHP")),
                    GiangVienChuNhiemId = DbHelper.I(LayCot(r, "GiangVienChuNhiemId")),
                    TrangThaiYeCau = DbHelper.S(LayCot(r, "TrangThaiYeCauMoiNhat", "TrangThaiYeCau"))
                });
            return kq;
        }

        public void LuuFull(int nd, bool isNew, string maHP, string maTQ, string ten, string maCTDT,
            string khoi, int tc, int? lt, int? th, string loai, bool cotLoi, int thuTu, int? boMonId, string maKhoa)
        {
            DbHelper.Exec("sp_TBM_LuuHocPhanFull",
                new SqlParameter("@NguoiDungId", nd),
                new SqlParameter("@IsNew", isNew),
                new SqlParameter("@MaHocPhan", maHP),
                new SqlParameter("@MaTuQuan", maTQ),
                new SqlParameter("@TenMonHoc", ten),
                new SqlParameter("@MaCTDT", maCTDT),
                new SqlParameter("@KhoiKienThuc", khoi),
                new SqlParameter("@SoTinChi", tc),
                new SqlParameter("@SoTinChiLyThuyet", DbHelper.O(lt)),
                new SqlParameter("@SoTinChiThucHanh", DbHelper.O(th)),
                new SqlParameter("@LoaiHP", loai),
                new SqlParameter("@LaHocPhanCotLoi", cotLoi),
                new SqlParameter("@ThuTu", thuTu),
                new SqlParameter("@BoMonId", DbHelper.O(boMonId)),
                new SqlParameter("@MaKhoaQuanLy", DbHelper.O(maKhoa)));
        }

        public List<MaTranFullDto> LayMaTranFull(string maCTDT)
        {
            var kq = new List<MaTranFullDto>();
            foreach (DataRow r in DbHelper.Proc("sp_TBM_MaTranFull", new SqlParameter("@MaCTDT", maCTDT)).Rows)
                kq.Add(new MaTranFullDto
                {
                    STT = Convert.ToInt32(r["STT"]),
                    MaHocPhan = DbHelper.S(r["MaHocPhan"]),
                    MaTuQuan = DbHelper.S(r["MaTuQuan"]),
                    TenMonHoc = DbHelper.S(r["TenMonHoc"]),
                    KhoiKienThuc = DbHelper.S(r["KhoiKienThuc"]),
                    SoTinChi = DbHelper.I(r["SoTinChi"]),
                    LoaiHP = DbHelper.S(r["LoaiHP"]),
                    PLO1 = DbHelper.S(r["PLO1"]),
                    PLO2 = DbHelper.S(r["PLO2"]),
                    PLO3 = DbHelper.S(r["PLO3"]),
                    PLO4 = DbHelper.S(r["PLO4"]),
                    PLO5 = DbHelper.S(r["PLO5"]),
                    PLO6 = DbHelper.S(r["PLO6"]),
                    PLO7 = DbHelper.S(r["PLO7"]),
                    PLO8 = DbHelper.S(r["PLO8"]),
                    PLO9 = DbHelper.S(r["PLO9"])
                });
            return kq;
        }

        public void LuuCellPLO(int nd, string maHP, string maPLO, string kyHieu)
        {
            DbHelper.Exec("sp_TBM_LuuCellPLO",
                new SqlParameter("@NguoiDungId", nd),
                new SqlParameter("@MaHocPhan", maHP),
                new SqlParameter("@MaPLO", maPLO),
                new SqlParameter("@KyHieu", DbHelper.O(kyHieu)));
        }

        public void XoaHocPhan(int nd, string maHP)
        {
            DbHelper.Exec("sp_TBM_XoaHocPhan",
                new SqlParameter("@NguoiDungId", nd),
                new SqlParameter("@MaHocPhan", maHP));
        }

        public void GuiYeCauSua(int nd, string maHP, string jsonDeXuat, string jsonMaTran, string moTa, string maCTDT = null)
        {
            DbHelper.Exec("sp_TBM_GuiYeCauSuaHocPhan",
                new SqlParameter("@NguoiDungId", nd),
                new SqlParameter("@MaHocPhan", maHP),
                new SqlParameter("@JsonDeXuat", DbHelper.O(jsonDeXuat)),
                new SqlParameter("@JsonMaTranPLO", DbHelper.O(jsonMaTran)),
                new SqlParameter("@MoTaYeCau", DbHelper.O(moTa)), new SqlParameter("@MaCTDT", DbHelper.O(maCTDT)));
        }

        public List<YeCauDto> LayYeCauCuaToi(int nd)
        {
            var kq = new List<YeCauDto>();
            foreach (DataRow r in DbHelper.Proc("sp_TBM_DanhSachYeCauCuaBoMon", new SqlParameter("@NguoiDungId", nd)).Rows)
                kq.Add(new YeCauDto
                {
                    YeCauId = Convert.ToInt32(r["YeCauId"]),
                    HocPhanId = Convert.ToInt32(r["HocPhanId"]),
                    MaHocPhan = DbHelper.S(r["MaHocPhan"]),
                    TenMonHoc = DbHelper.S(r["TenMonHoc"]),
                    MoTaYeCau = DbHelper.S(r["MoTaYeCau"]),
                    TrangThai = DbHelper.S(r["TrangThai"]),
                    NgayTao = r["NgayTao"] as DateTime?,
                    NgayXuLy = r["NgayXuLy"] as DateTime?,
                    NguoiXuLy = DbHelper.S(r["NguoiXuLy"]),
                    LyDoTuChoi = DbHelper.S(r["LyDoTuChoi"])
                });
            return kq;
        }

        public List<CTDTBoMonDto> LayCTDT_CoMonCuaBoMon(int nd)
        {
            var kq = new List<CTDTBoMonDto>();
            foreach (DataRow r in DbHelper.Proc("sp_TBM_DanhSachCTDT_CoMonCuaBoMon", new SqlParameter("@NguoiDungId", nd)).Rows)
                kq.Add(new CTDTBoMonDto
                {
                    CTDTId = Convert.ToInt32(r["CTDTId"]),
                    MaCTDT = DbHelper.S(r["MaCTDT"]),
                    TenCTDT = DbHelper.S(r["TenCTDT"]),
                    NamBanHanh = Convert.ToInt32(r["NamBanHanh"]),
                    KhoaQuanLy = DbHelper.S(r["KhoaQuanLy"]),
                    SoMonCuaBoMon = Convert.ToInt32(r["SoMonCuaBoMon"]),
                    TongSoMon = Convert.ToInt32(r["TongSoMon"])
                });
            return kq;
        }
    }
}