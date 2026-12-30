using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using KLCN055_QuanLyDiemCDR.Data;
using KLCN055_QuanLyDiemCDR.Areas.TBM.Data.DTOs;

namespace KLCN055_QuanLyDiemCDR.Areas.TBM.Data.Repositories
{
    public class OBERepository
    {
        public List<PLODto> LayDanhSachPLO(string maCTDT)
        {
            var kq = new List<PLODto>();
            foreach (DataRow r in DbHelper.Proc("sp_TBM_DanhSachPLO",
                new SqlParameter("@MaCTDT", DbHelper.O(maCTDT))).Rows)
                kq.Add(new PLODto
                {
                    PLOId = Convert.ToInt32(r["PLOId"]),
                    MaPLO = DbHelper.S(r["MaPLO"]),
                    NoiDungPLO = DbHelper.S(r["NoiDungPLO"]),
                    MucDoNangLuc_CuNhan = DbHelper.S(r["MucDoNangLuc_CuNhan"]),
                    MucDoNangLuc_KySu = DbHelper.S(r["MucDoNangLuc_KySu"]),
                    ThuTu = DbHelper.I(r["ThuTu"]),
                    MaCTDT = DbHelper.S(r["MaCTDT"]),
                    TenCTDT = DbHelper.S(r["TenCTDT"])
                });
            return kq;
        }

        public void LuuPLO(int nd, bool isNew, int? ploId, string maCTDT, string maPLO,
            string noiDung, string mucCN, string mucKS, int thuTu)
        {
            DbHelper.Exec("sp_TBM_LuuPLO",
                new SqlParameter("@NguoiDungId", nd),
                new SqlParameter("@IsNew", isNew),
                new SqlParameter("@PLOId", DbHelper.O(ploId)),
                new SqlParameter("@MaCTDT", maCTDT),
                new SqlParameter("@MaPLO", maPLO),
                new SqlParameter("@NoiDungPLO", DbHelper.O(noiDung)),
                new SqlParameter("@MucCuNhan", DbHelper.O(mucCN)),
                new SqlParameter("@MucKySu", DbHelper.O(mucKS)),
                new SqlParameter("@ThuTu", thuTu));
        }

        public void XoaPLO(int nd, int ploId)
        {
            DbHelper.Exec("sp_TBM_XoaPLO",
                new SqlParameter("@NguoiDungId", nd),
                new SqlParameter("@PLOId", ploId));
        }

        public List<CLOFullDto> LayDanhSachCLO(string maHP, string maCTDT = null)
        {
            var kq = new List<CLOFullDto>();
            foreach (DataRow r in DbHelper.Proc("sp_TBM_DanhSachCLO",
                new SqlParameter("@MaHocPhan", DbHelper.O(maHP)), new SqlParameter("@MaCTDT", DbHelper.O(maCTDT))).Rows)
                kq.Add(new CLOFullDto
                {
                    CLOId = Convert.ToInt32(r["CLOId"]),
                    MaCLO = DbHelper.S(r["MaCLO"]),
                    MoTa = DbHelper.S(r["MoTa"]),
                    MucNangLuc = DbHelper.I(r["MucNangLuc"]),
                    MucDoNangLuc_CuNhan = DbHelper.S(r["MucDoNangLuc_CuNhan"]),
                    MucDoNangLuc_KySu = DbHelper.S(r["MucDoNangLuc_KySu"]),
                    NguongDatPhanTram = DbHelper.I(r["NguongDatPhanTram"]),
                    MaHocPhan = DbHelper.S(r["MaHocPhan"]),
                    TenMonHoc = DbHelper.S(r["TenMonHoc"]),
                    MaCTDT = r.Table.Columns.Contains("MaCTDT") ? DbHelper.S(r["MaCTDT"]) : null
                });
            return kq;
        }

        public void LuuCLO(int nd, bool isNew, int? cloId, string maHP, string maCLO,
            string moTa, string mucCN, string mucKS, int nguong, string maCTDT = null)
        {
            DbHelper.Exec("sp_TBM_LuuCLOFull",
                new SqlParameter("@NguoiDungId", nd),
                new SqlParameter("@IsNew", isNew),
                new SqlParameter("@CLOId", DbHelper.O(cloId)),
                new SqlParameter("@MaHocPhan", maHP),
                new SqlParameter("@MaCLO", maCLO),
                new SqlParameter("@MoTa", DbHelper.O(moTa)),
                new SqlParameter("@MucCuNhan", DbHelper.O(mucCN)),
                new SqlParameter("@MucKySu", DbHelper.O(mucKS)),
                new SqlParameter("@NguongDat", nguong), new SqlParameter("@MaCTDT", DbHelper.O(maCTDT)));
        }

        public void XoaCLO(int nd, int cloId)
        {
            DbHelper.Exec("sp_TBM_XoaCLO",
                new SqlParameter("@NguoiDungId", nd),
                new SqlParameter("@CLOId", cloId));
        }

        public List<CLOPLODto> LayDanhSachCLOPLO()
        {
            var kq = new List<CLOPLODto>();
            foreach (DataRow r in DbHelper.Proc("sp_TBM_DanhSachCLO_PLO").Rows)
                kq.Add(new CLOPLODto
                {
                    CLOId = Convert.ToInt32(r["CLOId"]),
                    PLOId = Convert.ToInt32(r["PLOId"]),
                    MaCLO = DbHelper.S(r["MaCLO"]),
                    MaHocPhan = DbHelper.S(r["MaHocPhan"]),
                    TenMonHoc = DbHelper.S(r["TenMonHoc"]),
                    MaPLO = DbHelper.S(r["MaPLO"])
                });
            return kq;
        }

        public void ThemLienKet(int cloId, int ploId)
        {
            DbHelper.Exec("sp_TBM_ThemLienKetCLO_PLO",
                new SqlParameter("@CLOId", cloId),
                new SqlParameter("@PLOId", ploId));
        }

        public void XoaLienKet(int cloId, int ploId)
        {
            DbHelper.Exec("sp_TBM_XoaLienKetCLO_PLO",
                new SqlParameter("@CLOId", cloId),
                new SqlParameter("@PLOId", ploId));
        }

        public List<PLODto> LayPLOTheoCLO(int cloId)
        {
            var kq = new List<PLODto>();
            foreach (DataRow r in DbHelper.Sql(@"SELECT p.PLOId, p.MaPLO FROM CLO c
                JOIN HocPhan hp ON hp.HocPhanId=c.HocPhanId JOIN PLO p ON p.CTDTId=hp.CTDTId
                WHERE c.CLOId=@id ORDER BY p.ThuTu", new SqlParameter("@id", cloId)).Rows)
                kq.Add(new PLODto { PLOId = Convert.ToInt32(r["PLOId"]), MaPLO = DbHelper.S(r["MaPLO"]) });
            return kq;
        }
    }
}