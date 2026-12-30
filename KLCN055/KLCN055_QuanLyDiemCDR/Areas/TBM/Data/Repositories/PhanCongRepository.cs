using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using KLCN055_QuanLyDiemCDR.Data;
using KLCN055_QuanLyDiemCDR.Areas.TBM.Data.DTOs;

namespace KLCN055_QuanLyDiemCDR.Areas.TBM.Data.Repositories
{
    public class PhanCongRepository
    {
        public List<CTDTDto> LayDanhSachCTDT(int nd)
        {
            var ds = new List<CTDTDto>();
            foreach (DataRow r in DbHelper.Proc("sp_BCN_DanhSachCTDT",
                new SqlParameter("@NguoiDungId", nd)).Rows)
            {
                ds.Add(new CTDTDto
                {
                    MaCTDT = DbHelper.S(r["MaCTDT"]),
                    TenCTDT = DbHelper.S(r["TenCTDT"])
                });
            }
            return ds;
        }

        public HocPhanCNHPDto LayThongTinHP(int hpId, int nd)
        {
            var ds = DbHelper.ProcDataSet("sp_TBM_DanhSachPhanCongCNHP",
                new SqlParameter("@HocPhanId", hpId),
                new SqlParameter("@NguoiDungId", nd));
            if (ds.Tables[0].Rows.Count == 0) return null;
            var r = ds.Tables[0].Rows[0];
            return new HocPhanCNHPDto
            {
                HocPhanId = Convert.ToInt32(r["HocPhanId"]),
                MaHocPhan = DbHelper.S(r["MaHocPhan"]),
                TenMonHoc = DbHelper.S(r["TenMonHoc"]),
                SoTinChi = DbHelper.I(r["SoTinChi"]),
                CNHP_GiangVienId = DbHelper.I(r["CNHP_GiangVienId"]),
                CNHP_HoTen = DbHelper.S(r["CNHP_HoTen"])
            };
        }

        public List<GVPhanCongDto> LayGV_DaPhanCong(int hpId, int nd)
        {
            var kq = new List<GVPhanCongDto>();
            var ds = DbHelper.ProcDataSet("sp_TBM_DanhSachPhanCongCNHP",
                new SqlParameter("@HocPhanId", hpId),
                new SqlParameter("@NguoiDungId", nd));
            if (ds.Tables.Count > 1)
            {
                foreach (DataRow r in ds.Tables[1].Rows)
                    kq.Add(new GVPhanCongDto
                    {
                        GiangVienId = Convert.ToInt32(r["GiangVienId"]),
                        HoTen = DbHelper.S(r["HoTen"]),
                        BoMon = DbHelper.S(r["BoMon"]),
                        LaCNHP = DbHelper.B(r["LaCNHP"])
                    });
            }
            return kq;
        }

        public List<GVPhanCongDto> LayGV_TheoHocPhan(int hpId)
        {
            var kq = new List<GVPhanCongDto>();
            foreach (DataRow r in DbHelper.Proc("sp_TBM_DanhSachGiangVien_TheoHocPhan",
                new SqlParameter("@HocPhanId", hpId)).Rows)
                kq.Add(new GVPhanCongDto
                {
                    GiangVienId = Convert.ToInt32(r["GiangVienId"]),
                    HoTen = DbHelper.S(r["HoTen"]),
                    BoMon = DbHelper.S(r["TenBoMon"]),
                    LaCNHP = DbHelper.B(r["LaCNHP"])
                });
            return kq;
        }

        public void GanCNHP(int hpId, int? gvId, int nd)
        {
            DbHelper.Exec("sp_GanChuNhiemHocPhan",
                new SqlParameter("@HocPhanId", hpId),
                new SqlParameter("@GiangVienId", gvId ?? (object)DBNull.Value),
                new SqlParameter("@NguoiThucHien", nd));
        }
    }
}