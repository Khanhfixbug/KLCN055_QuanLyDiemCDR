using System.Collections.Generic;
using System.Data;
using KLCN055_QuanLyDiemCDR.Data;
using KLCN055_QuanLyDiemCDR.Areas.TBM.Data.DTOs;

namespace KLCN055_QuanLyDiemCDR.Areas.TBM.Data.Repositories
{
    public class CTDTRepository
    {
        public List<CTDTDto> LayDanhSachCTDT()
        {
            var kq = new List<CTDTDto>();
            foreach (DataRow r in DbHelper.Sql("SELECT CTDTId, MaCTDT, TenCTDT, KhoaApDung, KhoaQuanLy, NamBanHanh, SoPLO, SoHocPhan FROM vw_DanhSachCTDT ORDER BY NamBanHanh DESC, MaCTDT").Rows)
                kq.Add(new CTDTDto
                {
                    CTDTId = System.Convert.ToInt32(r["CTDTId"]),
                    MaCTDT = DbHelper.S(r["MaCTDT"]),
                    TenCTDT = DbHelper.S(r["TenCTDT"]),
                    KhoaApDung = DbHelper.S(r["KhoaApDung"]),
                    KhoaQuanLy = DbHelper.S(r["KhoaQuanLy"]),
                    NamBanHanh = System.Convert.ToInt32(r["NamBanHanh"]),
                    SoPLO = System.Convert.ToInt32(r["SoPLO"]),
                    SoHocPhan = System.Convert.ToInt32(r["SoHocPhan"])
                });
            return kq;
        }

        public List<BoMonDto> LayDanhSachBoMon()
        {
            var kq = new List<BoMonDto>();
            foreach (DataRow r in DbHelper.Sql("SELECT BoMonId, MaBoMon, TenBoMon FROM BoMon ORDER BY TenBoMon").Rows)
                kq.Add(new BoMonDto
                {
                    BoMonId = System.Convert.ToInt32(r["BoMonId"]),
                    MaBoMon = DbHelper.S(r["MaBoMon"]),
                    TenBoMon = DbHelper.S(r["TenBoMon"])
                });
            return kq;
        }

        public List<KhoaDto> LayDanhSachKhoa()
        {
            var kq = new List<KhoaDto>();
            foreach (DataRow r in DbHelper.Sql("SELECT MaKhoa, TenKhoa FROM Khoa ORDER BY MaKhoa").Rows)
                kq.Add(new KhoaDto
                {
                    MaKhoa = DbHelper.S(r["MaKhoa"]),
                    TenKhoa = DbHelper.S(r["TenKhoa"])
                });
            return kq;
        }
    }
}