using System;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using KLCN055_QuanLyDiemCDR.Areas.TBM.Data.Repositories;
using KLCN055_QuanLyDiemCDR.Data;
using OfficeOpenXml;
using OfficeOpenXml.Style;

namespace KLCN055_QuanLyDiemCDR.Areas.BCN.Data.Repositories
{
    /// <summary>Sinh viên dự kiến tốt nghiệp: đủ điểm mọi PLO của CTĐT và mọi PLO đạt (công thức nằm ở CSDL: sp_BCN_DanhSachDuKienTotNghiep).</summary>
    public class TotNghiepRepository
    {
        /// <summary>Bảng 0: mã PLO; bảng 1: điểm PLO từng sinh viên đủ điều kiện (dạng dọc); bảng 2: sĩ số khóa và số sinh viên đủ điều kiện.</summary>
        public DataSet LayDanhSach(string maCTDT, string maKhoa)
        {
            return DbHelper.ProcDataSet("dbo.sp_BCN_DanhSachDuKienTotNghiep",
                new SqlParameter("@MaCTDT", maCTDT),
                new SqlParameter("@MaKhoa", string.IsNullOrEmpty(maKhoa) ? (object)DBNull.Value : maKhoa));
        }

        public byte[] TaoExcel(DataSet ds, string maCTDT, string maKhoa)
        {
            var dsMaPLO = ds.Tables[0].AsEnumerable().Select(r => DbHelper.S(r["MaPLO"])).ToList();
            var dsSV = PLOBaoCaoRepository.GhepCotTheoPLO(ds.Tables[1], dsMaPLO);
            var tong = ds.Tables[2].Rows[0];
            using (var pkg = new ExcelPackage())
            {
                var ws = pkg.Workbook.Worksheets.Add("Dự kiến tốt nghiệp");
                ws.Cells[1, 1].Value = "DANH SÁCH SINH VIÊN DỰ KIẾN TỐT NGHIỆP";
                ws.Cells[1, 1].Style.Font.Bold = true; ws.Cells[1, 1].Style.Font.Size = 14;
                ws.Cells[2, 1].Value = "CTĐT: " + maCTDT + (string.IsNullOrEmpty(maKhoa) ? " · Tất cả khóa" : " · Khóa " + maKhoa)
                    + " · Đủ điều kiện: " + tong["SoSVDuDieuKien"] + "/" + tong["TongSVKhoa"] + " sinh viên";
                ws.Cells[3, 1].Value = "Điều kiện: có điểm mọi PLO của chương trình và mọi PLO đạt từ 4,0 (thang 10).";

                var cot = new System.Collections.Generic.List<string> { "STT", "MSSV", "Họ tên", "Lớp", "Khóa" };
                cot.AddRange(dsMaPLO);
                for (int i = 0; i < cot.Count; i++) ws.Cells[5, i + 1].Value = cot[i];
                var tieuDe = ws.Cells[5, 1, 5, cot.Count];
                tieuDe.Style.Font.Bold = true;
                tieuDe.Style.Fill.PatternType = ExcelFillStyle.Solid;
                tieuDe.Style.Fill.BackgroundColor.SetColor(Color.LightGray);

                int dong = 6;
                foreach (var sv in dsSV)
                {
                    ws.Cells[dong, 1].Value = dong - 5;
                    ws.Cells[dong, 2].Value = sv.MaSV; ws.Cells[dong, 3].Value = sv.HoTen;
                    ws.Cells[dong, 4].Value = sv.Lop; ws.Cells[dong, 5].Value = sv.MaKhoa;
                    for (int i = 0; i < dsMaPLO.Count; i++)
                    {
                        decimal? diem; sv.Diem.TryGetValue(dsMaPLO[i], out diem);
                        ws.Cells[dong, 6 + i].Value = diem;
                    }
                    dong++;
                }
                ws.Cells[ws.Dimension.Address].AutoFitColumns();
                return pkg.GetAsByteArray();
            }
        }
    }
}
