using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using KLCN055_QuanLyDiemCDR.Areas.TBM.Data.DTOs;
using KLCN055_QuanLyDiemCDR.Data;
using OfficeOpenXml;
using OfficeOpenXml.Style;

namespace KLCN055_QuanLyDiemCDR.Areas.TBM.Data.Repositories
{
    /// <summary>Một dòng điểm PLO của sinh viên (đã ghép cột theo từng PLO).</summary>
    public class SvPLORow
    {
        public string MaSV { get; set; }
        public string HoTen { get; set; }
        public string Lop { get; set; }
        public string MaKhoa { get; set; }
        public Dictionary<string, decimal?> Diem { get; set; }   // MaPLO -> điểm
        public Dictionary<string, bool> Dat { get; set; }        // MaPLO -> đạt
        public bool CoPLOChuaDat { get { return Dat.Values.Any(d => !d); } }
    }

    /// <summary>Báo cáo kết quả đạt PLO theo CTĐT và khóa, dùng chung cho TBM và BCN Khoa (công thức nằm ở CSDL: sp_BaoCao_PLO_TheoKhoa).</summary>
    public class PLOBaoCaoRepository
    {
        public List<CTDTDto> LayDanhSachCTDT(int nguoiDungId)
        {
            var ds = new List<CTDTDto>();
            foreach (DataRow r in DbHelper.Proc("sp_BCN_DanhSachCTDT", new SqlParameter("@NguoiDungId", nguoiDungId)).Rows)
                ds.Add(new CTDTDto { MaCTDT = DbHelper.S(r["MaCTDT"]), TenCTDT = DbHelper.S(r["TenCTDT"]) });
            return ds;
        }

        public List<string> LayDanhSachKhoa(string maCTDT)
        {
            var ds = new List<string>();
            if (string.IsNullOrEmpty(maCTDT)) return ds;
            foreach (DataRow r in DbHelper.Sql(
                @"SELECT kd.MaKhoa FROM KhoaDaoTao kd JOIN ChuongTrinhDaoTao c ON c.CTDTId = kd.CTDTId
                  WHERE c.MaCTDT = @m ORDER BY kd.NamTuyenSinh DESC", new SqlParameter("@m", maCTDT)).Rows)
                ds.Add(DbHelper.S(r["MaKhoa"]));
            return ds;
        }

        /// <summary>Bảng 0: thống kê từng PLO; bảng 1: điểm PLO từng sinh viên (dạng dọc); bảng 2: sĩ số.</summary>
        public DataSet LayBaoCao(string maCTDT, string maKhoa)
        {
            return DbHelper.ProcDataSet("dbo.sp_BaoCao_PLO_TheoKhoa",
                new SqlParameter("@MaCTDT", maCTDT),
                new SqlParameter("@MaKhoa", string.IsNullOrEmpty(maKhoa) ? (object)DBNull.Value : maKhoa));
        }

        public static List<SvPLORow> GhepCotTheoPLO(DataTable dong, IEnumerable<string> dsMaPLO)
        {
            var kq = new List<SvPLORow>();
            foreach (var g in dong.AsEnumerable().GroupBy(r => Convert.ToInt32(r["SinhVienId"])))
            {
                var dau = g.First();
                var sv = new SvPLORow
                {
                    MaSV = DbHelper.S(dau["MaSV"]),
                    HoTen = (DbHelper.S(dau["HoLot"]) + " " + DbHelper.S(dau["Ten"])).Trim(),
                    Lop = DbHelper.S(dau["Lop"]),
                    MaKhoa = DbHelper.S(dau["MaKhoa"]),
                    Diem = new Dictionary<string, decimal?>(),
                    Dat = new Dictionary<string, bool>()
                };
                foreach (var r in g)
                {
                    string ma = DbHelper.S(r["MaPLO"]);
                    sv.Diem[ma] = r["DiemPLO"] == DBNull.Value ? (decimal?)null : Convert.ToDecimal(r["DiemPLO"]);
                    sv.Dat[ma] = Convert.ToInt32(r["Dat"]) == 1;
                }
                kq.Add(sv);
            }
            return kq.OrderBy(s => s.MaSV).ToList();
        }

        public byte[] TaoExcel(DataSet ds, string maCTDT, string maKhoa)
        {
            var dsMaPLO = ds.Tables[0].AsEnumerable().Select(r => DbHelper.S(r["MaPLO"])).ToList();
            var dsSV = GhepCotTheoPLO(ds.Tables[1], dsMaPLO);
            using (var pkg = new ExcelPackage())
            {
                var ws = pkg.Workbook.Worksheets.Add("Tổng hợp PLO");
                ws.Cells[1, 1].Value = "KẾT QUẢ ĐẠT CHUẨN ĐẦU RA CHƯƠNG TRÌNH (PLO)";
                ws.Cells[1, 1].Style.Font.Bold = true; ws.Cells[1, 1].Style.Font.Size = 14;
                ws.Cells[2, 1].Value = "CTĐT: " + maCTDT + (string.IsNullOrEmpty(maKhoa) ? " · Tất cả khóa" : " · Khóa " + maKhoa)
                    + " · Sĩ số: " + ds.Tables[2].Rows[0][0];
                ws.Cells[3, 1].Value = "Chỉ tính học phần cốt lõi, lớp đã công bố điểm; PLO đạt khi từ 4,0 (thang 10), theo QĐ 5396/QĐ-DCT.";
                string[] tieuDe = { "Mã PLO", "Nội dung", "SV có điểm", "SV đạt", "Tỷ lệ đạt (%)", "Điểm TB", "Số CLO cốt lõi gắn PLO" };
                for (int i = 0; i < tieuDe.Length; i++) ws.Cells[5, i + 1].Value = tieuDe[i];
                int dong = 6;
                foreach (DataRow r in ds.Tables[0].Rows)
                {
                    ws.Cells[dong, 1].Value = DbHelper.S(r["MaPLO"]);
                    ws.Cells[dong, 2].Value = DbHelper.S(r["NoiDungPLO"]);
                    ws.Cells[dong, 3].Value = Convert.ToInt32(r["TongSVCoDiem"]);
                    ws.Cells[dong, 4].Value = Convert.ToInt32(r["SoSVDat"]);
                    ws.Cells[dong, 5].Value = r["TyLeDat"] == DBNull.Value ? (object)null : Convert.ToDecimal(r["TyLeDat"]);
                    ws.Cells[dong, 6].Value = r["DiemTB"] == DBNull.Value ? (object)null : Convert.ToDecimal(r["DiemTB"]);
                    ws.Cells[dong, 7].Value = Convert.ToInt32(r["SoCLOCotLoi"]);
                    dong++;
                }
                Kieu(ws.Cells[5, 1, 5, tieuDe.Length]);
                ws.Cells[ws.Dimension.Address].AutoFitColumns();
                ws.Column(2).Width = 50;

                var ws2 = pkg.Workbook.Worksheets.Add("Chi tiết sinh viên");
                var cot = new List<string> { "MSSV", "Họ tên", "Lớp", "Khóa" };
                cot.AddRange(dsMaPLO); cot.Add("Kết luận");
                for (int i = 0; i < cot.Count; i++) ws2.Cells[1, i + 1].Value = cot[i];
                Kieu(ws2.Cells[1, 1, 1, cot.Count]);
                int d2 = 2;
                foreach (var sv in dsSV)
                {
                    ws2.Cells[d2, 1].Value = sv.MaSV; ws2.Cells[d2, 2].Value = sv.HoTen;
                    ws2.Cells[d2, 3].Value = sv.Lop; ws2.Cells[d2, 4].Value = sv.MaKhoa;
                    for (int i = 0; i < dsMaPLO.Count; i++)
                    {
                        decimal? diem; sv.Diem.TryGetValue(dsMaPLO[i], out diem);
                        var o = ws2.Cells[d2, 5 + i];
                        o.Value = diem;
                        if (diem.HasValue && !sv.Dat[dsMaPLO[i]])
                        {
                            o.Style.Fill.PatternType = ExcelFillStyle.Solid;
                            o.Style.Fill.BackgroundColor.SetColor(Color.FromArgb(255, 205, 210));
                        }
                    }
                    ws2.Cells[d2, 5 + dsMaPLO.Count].Value = sv.CoPLOChuaDat ? "Có PLO chưa đạt" : "Đạt các PLO đã có điểm";
                    d2++;
                }
                ws2.Cells[ws2.Dimension.Address].AutoFitColumns();
                return pkg.GetAsByteArray();
            }
        }

        private static void Kieu(ExcelRange h)
        {
            h.Style.Font.Bold = true;
            h.Style.Fill.PatternType = ExcelFillStyle.Solid;
            h.Style.Fill.BackgroundColor.SetColor(Color.LightGray);
        }
    }
}
