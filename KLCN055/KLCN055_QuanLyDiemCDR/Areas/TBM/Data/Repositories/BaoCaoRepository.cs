using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using KLCN055_QuanLyDiemCDR.Data;
using KLCN055_QuanLyDiemCDR.Areas.TBM.Data.DTOs;

namespace KLCN055_QuanLyDiemCDR.Areas.TBM.Data.Repositories
{
    public class BaoCaoRepository
    {
        public List<LopHPDto> LayDanhSachLop()
        {
            var kq = new List<LopHPDto>();
            foreach (DataRow r in DbHelper.Proc("sp_TBM_DanhSachLopHP").Rows)
                kq.Add(new LopHPDto
                {
                    LopHocPhanId = Convert.ToInt32(r["LopHocPhanId"]),
                    MaLopHP = DbHelper.S(r["MaLopHP"]),
                    TenMonHoc = DbHelper.S(r["TenMonHoc"]),
                    HocKy = DbHelper.I(r["HocKy"]),
                    NamHoc = DbHelper.S(r["NamHoc"])
                });
            return kq;
        }

        public List<BaoCaoCLODto> LayKetQuaCLO(int lopId)
        {
            var kq = new List<BaoCaoCLODto>();
            foreach (DataRow r in DbHelper.Proc("sp_BaoCao_KetQuaCLO_Lop",
                new SqlParameter("@LopHocPhanId", lopId)).Rows)
                kq.Add(new BaoCaoCLODto
                {
                    MaCLO = DbHelper.S(r["MaCLO"]),
                    MoTa = DbHelper.S(r["MoTa"]),
                    NguongDatPhanTram = DbHelper.I(r["NguongDatPhanTram"]),
                    TongSV = DbHelper.I(r["TongSV"]),
                    SoSVDat = DbHelper.I(r["SoSVDat"]),
                    TyLeDat = r["TyLeDat"] as decimal?,
                    KetLuan = DbHelper.S(r["KetLuan"])
                });
            return kq;
        }

        public Tuple<List<BaoCaoCDRDto>, BaoCaoCDRTomTat> LayKetQuaCDR(int lopId)
        {
            var ds = new List<BaoCaoCDRDto>();
            var dset = DbHelper.ProcDataSet("sp_BaoCao_KetQuaCDR_Lop",
                new SqlParameter("@LopHocPhanId", lopId));
            foreach (DataRow r in dset.Tables[0].Rows)
                ds.Add(new BaoCaoCDRDto
                {
                    MaSV = DbHelper.S(r["MaSV"]),
                    HoLot = DbHelper.S(r["HoLot"]),
                    Ten = DbHelper.S(r["Ten"]),
                    DiemQuaTrinh = r["DiemQuaTrinh"] as decimal?,
                    DiemCuoiKy = r["DiemCuoiKy"] as decimal?,
                    DiemGPATongKet = r["DiemGPATongKet"] as decimal?,
                    KetQuaDatCDR = DbHelper.S(r["KetQuaDatCDR"])
                });
            var tt = new BaoCaoCDRTomTat();
            if (dset.Tables.Count > 1 && dset.Tables[1].Rows.Count > 0)
            {
                var s = dset.Tables[1].Rows[0];
                tt.TongSV = Convert.ToInt32(s["TongSV"]);
                tt.SoSVDat = DbHelper.I(s["SoSVDat"]);
                tt.GPATrungBinh = s["GPATrungBinh"] as decimal?;
            }
            return Tuple.Create(ds, tt);
        }

        public List<MaTranFullDto> LayMaTranCTDT(string maCTDT)
        {
            var kq = new List<MaTranFullDto>();
            foreach (DataRow r in DbHelper.Proc("sp_TBM_MaTranFull",
                new SqlParameter("@MaCTDT", maCTDT)).Rows)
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
    }
}