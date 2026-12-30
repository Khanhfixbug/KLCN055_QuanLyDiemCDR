using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using KLCN055_QuanLyDiemCDR.Data;                 // 👈 để dùng DbHelper
using KLCN055_QuanLyDiemCDR.Areas.TBM.Data.DTOs;   // 👈 để dùng DiemChiTietDto

namespace KLCN055_QuanLyDiemCDR.Areas.TBM.Data.Repositories
{
    public class DiemRepository
    {
        // 👇 ĐOẠN CODE BẠN HỎI - ĐẶT TRONG CLASS NÀY
        public List<DiemChiTietDto> LayBangDiemChiTiet(int lopHocPhanId)
        {
            var ds = new List<DiemChiTietDto>();

            var dt = DbHelper.Sql(@"
                SELECT MaSV, HoLot, Ten,
                       DiemQuaTrinh, DiemCuoiKy, DiemGPATongKet AS DiemTongKet,
                       GPATichLuy, KetQuaDatCDR,
                       CASE WHEN ISNULL(DiemGPATongKet, 0) >= 4.0 THEN N'Đạt' ELSE N'Không đạt' END AS KetQua
                FROM v_BangDiemGPA_LopHP
                WHERE LopHocPhanId = @lop
                ORDER BY MaSV",
                new SqlParameter("@lop", lopHocPhanId));

            foreach (DataRow r in dt.Rows)
            {
                ds.Add(new DiemChiTietDto
                {
                    MaSV = DbHelper.S(r["MaSV"]),
                    HoLot = DbHelper.S(r["HoLot"]),
                    Ten = DbHelper.S(r["Ten"]),
                    DiemQuaTrinh = r["DiemQuaTrinh"] == DBNull.Value ? (decimal?)null : Convert.ToDecimal(r["DiemQuaTrinh"]),
                    DiemCuoiKy = r["DiemCuoiKy"] == DBNull.Value ? (decimal?)null : Convert.ToDecimal(r["DiemCuoiKy"]),
                    DiemTongKet = r["DiemTongKet"] == DBNull.Value ? (decimal?)null : Convert.ToDecimal(r["DiemTongKet"]),
                    GPATichLuy = r["GPATichLuy"] == DBNull.Value ? (decimal?)null : Convert.ToDecimal(r["GPATichLuy"]),
                    KetQuaDatCDR = DbHelper.S(r["KetQuaDatCDR"]),
                    KetQua = DbHelper.S(r["KetQua"])
                });
            }
            return ds;
        }
    }
}