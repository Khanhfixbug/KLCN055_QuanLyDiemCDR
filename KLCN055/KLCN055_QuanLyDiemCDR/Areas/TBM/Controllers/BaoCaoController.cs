using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Web.Mvc;
using KLCN055_QuanLyDiemCDR.Areas.TBM.Data.DTOs;
using KLCN055_QuanLyDiemCDR.Areas.TBM.Data.Repositories;
using KLCN055_QuanLyDiemCDR.Areas.TBM.Services;
using OfficeOpenXml;
using OfficeOpenXml.Style;

namespace KLCN055_QuanLyDiemCDR.Areas.TBM.Controllers
{
    public class BaoCaoController : TBMBaseController
    {
        private readonly BaoCaoRepository _r = new BaoCaoRepository();
        private readonly CTDTService _ctdt = new CTDTService();

        // GET: TBM/BaoCao/Index
        public ActionResult Index(int? lopHocPhanId = null, string maCTDT = "", int loaiBaoCao = 3)
        {
            ViewBag.DsLop = _r.LayDanhSachLop();
            ViewBag.DsCTDT = _ctdt.LayDanhSachCTDT();
            ViewBag.Loai = loaiBaoCao;
            ViewBag.LopChon = lopHocPhanId;
            ViewBag.CTDTChon = maCTDT ?? "";

            // Khởi tạo null để tránh lỗi NullReferenceException trong View
            ViewBag.DsCLO = null;
            ViewBag.DsCDR = null;
            ViewBag.TomTat = null;
            ViewBag.DsMaTran = null;

            var lop = _r.LayDanhSachLop().FirstOrDefault(x => x.LopHocPhanId == lopHocPhanId);
            ViewBag.TenLop = lop != null ? lop.MaLopHP + " - " + lop.TenMonHoc : "";

            if (loaiBaoCao == 1 && lopHocPhanId.HasValue)
            {
                ViewBag.DsCLO = _r.LayKetQuaCLO(lopHocPhanId.Value);
            }
            else if (loaiBaoCao == 2 && lopHocPhanId.HasValue)
            {
                var t = _r.LayKetQuaCDR(lopHocPhanId.Value);
                ViewBag.DsCDR = t.Item1;
                ViewBag.TomTat = t.Item2;
            }
            else if (loaiBaoCao == 3 && !string.IsNullOrEmpty(maCTDT))
            {
                ViewBag.DsMaTran = _r.LayMaTranCTDT(maCTDT);
            }

            return View();
        }

        // GET: TBM/BaoCao/XuatExcel
        public ActionResult XuatExcel(int loaiBaoCao, int? lopHocPhanId, string maCTDT)
        {
            using (var pkg = new ExcelPackage())
            {
                var ws = pkg.Workbook.Worksheets.Add("BaoCao");
                int row = 1;

                if (loaiBaoCao == 1 && lopHocPhanId.HasValue)
                {
                    ws.Cells[row, 1].Value = "BÁO CÁO 1: KẾT QUẢ CLO THEO LỚP HỌC PHẦN";
                    ws.Cells[row, 1].Style.Font.Bold = true;
                    ws.Cells[row, 1].Style.Font.Size = 14;
                    row += 2;

                    ws.Cells[row, 1].Value = "Mã CLO"; ws.Cells[row, 2].Value = "Mô tả";
                    ws.Cells[row, 3].Value = "Ngưỡng đạt"; ws.Cells[row, 4].Value = "Tổng SV";
                    ws.Cells[row, 5].Value = "SV đạt"; ws.Cells[row, 6].Value = "Tỷ lệ đạt (%)";
                    ws.Cells[row, 7].Value = "Kết luận";

                    using (var header = ws.Cells[row, 1, row, 7])
                    {
                        header.Style.Font.Bold = true;
                        header.Style.Fill.PatternType = ExcelFillStyle.Solid;
                        header.Style.Fill.BackgroundColor.SetColor(Color.LightGray);
                    }
                    row++;

                    foreach (var c in _r.LayKetQuaCLO(lopHocPhanId.Value))
                    {
                        ws.Cells[row, 1].Value = c.MaCLO;
                        ws.Cells[row, 2].Value = c.MoTa;
                        ws.Cells[row, 3].Value = c.NguongDatPhanTram;
                        ws.Cells[row, 4].Value = c.TongSV;
                        ws.Cells[row, 5].Value = c.SoSVDat;
                        ws.Cells[row, 6].Value = c.TyLeDat;
                        ws.Cells[row, 7].Value = c.KetLuan;

                        // Tô màu kết luận
                        if (c.KetLuan == "ĐẠT") ws.Cells[row, 7].Style.Font.Color.SetColor(Color.Green);
                        else ws.Cells[row, 7].Style.Font.Color.SetColor(Color.Red);

                        row++;
                    }
                }
                else if (loaiBaoCao == 2 && lopHocPhanId.HasValue)
                {
                    ws.Cells[row, 1].Value = "BÁO CÁO 2: KẾT QUẢ ĐẠT CDR THEO LỚP HỌC PHẦN";
                    ws.Cells[row, 1].Style.Font.Bold = true;
                    ws.Cells[row, 1].Style.Font.Size = 14;
                    row += 2;

                    ws.Cells[row, 1].Value = "Mã SV"; ws.Cells[row, 2].Value = "Họ tên";
                    ws.Cells[row, 3].Value = "Điểm QT"; ws.Cells[row, 4].Value = "Điểm CK";
                    ws.Cells[row, 5].Value = "Tổng kết"; ws.Cells[row, 6].Value = "Kết quả CDR";

                    using (var header = ws.Cells[row, 1, row, 6])
                    {
                        header.Style.Font.Bold = true;
                        header.Style.Fill.PatternType = ExcelFillStyle.Solid;
                        header.Style.Fill.BackgroundColor.SetColor(Color.LightGray);
                    }
                    row++;

                    var t = _r.LayKetQuaCDR(lopHocPhanId.Value);
                    foreach (var s in t.Item1)
                    {
                        ws.Cells[row, 1].Value = s.MaSV;
                        ws.Cells[row, 2].Value = (s.HoLot + " " + s.Ten).Trim();
                        ws.Cells[row, 3].Value = s.DiemQuaTrinh;
                        ws.Cells[row, 4].Value = s.DiemCuoiKy;
                        ws.Cells[row, 5].Value = s.DiemGPATongKet;
                        ws.Cells[row, 6].Value = s.KetQuaDatCDR;

                        if (s.KetQuaDatCDR == "ĐẠT") ws.Cells[row, 6].Style.Font.Color.SetColor(Color.Green);
                        else ws.Cells[row, 6].Style.Font.Color.SetColor(Color.Red);

                        row++;
                    }

                    row++;
                    ws.Cells[row, 1].Value = "TỔNG KẾT";
                    ws.Cells[row, 1].Style.Font.Bold = true;
                    ws.Cells[row, 2].Value = "Tổng SV: " + t.Item2.TongSV;
                    ws.Cells[row, 3].Value = "SV đạt: " + t.Item2.SoSVDat;
                    double tyLe = t.Item2.TongSV > 0 ? Math.Round((double)(t.Item2.SoSVDat ?? 0) * 100 / t.Item2.TongSV, 1) : 0;
                    ws.Cells[row, 4].Value = "Tỷ lệ đạt: " + tyLe + "%";
                    ws.Cells[row, 5].Value = "GPA TB: " + t.Item2.GPATrungBinh;
                }
                else if (loaiBaoCao == 3 && !string.IsNullOrEmpty(maCTDT))
                {
                    ws.Cells[row, 1].Value = "BÁO CÁO 3: MA TRẬN CTĐT – PLO (" + maCTDT + ")";
                    ws.Cells[row, 1].Style.Font.Bold = true;
                    ws.Cells[row, 1].Style.Font.Size = 14;
                    row += 2;

                    string[] hd = { "STT", "Tên môn học", "Mã HP", "Mã tự quản", "Khối KT", "TC", "Loại HP",
                                    "PLO1","PLO2","PLO3","PLO4","PLO5","PLO6","PLO7","PLO8","PLO9" };
                    for (int i = 0; i < hd.Length; i++)
                    {
                        ws.Cells[row, i + 1].Value = hd[i];
                        ws.Cells[row, i + 1].Style.Font.Bold = true;
                        ws.Cells[row, i + 1].Style.Fill.PatternType = ExcelFillStyle.Solid;
                        ws.Cells[row, i + 1].Style.Fill.BackgroundColor.SetColor(Color.LightGray);
                    }
                    row++;

                    foreach (var m in _r.LayMaTranCTDT(maCTDT))
                    {
                        ws.Cells[row, 1].Value = m.STT;
                        ws.Cells[row, 2].Value = m.TenMonHoc;
                        ws.Cells[row, 3].Value = m.MaHocPhan;
                        ws.Cells[row, 4].Value = m.MaTuQuan;
                        ws.Cells[row, 5].Value = m.KhoiKienThuc;
                        ws.Cells[row, 6].Value = m.SoTinChi;
                        ws.Cells[row, 7].Value = m.LoaiHP;
                        ws.Cells[row, 8].Value = m.PLO1;
                        ws.Cells[row, 9].Value = m.PLO2;
                        ws.Cells[row, 10].Value = m.PLO3;
                        ws.Cells[row, 11].Value = m.PLO4;
                        ws.Cells[row, 12].Value = m.PLO5;
                        ws.Cells[row, 13].Value = m.PLO6;
                        ws.Cells[row, 14].Value = m.PLO7;
                        ws.Cells[row, 15].Value = m.PLO8;
                        ws.Cells[row, 16].Value = m.PLO9;
                        row++;
                    }
                }
                else
                {
                    return HttpNotFound("Thiếu tham số báo cáo.");
                }

                ws.Cells.AutoFitColumns();
                string tenFile = "BaoCao_Mau" + loaiBaoCao + "_" + DateTime.Now.ToString("yyyyMMdd_HHmmss") + ".xlsx";

                return File(pkg.GetAsByteArray(),
                    "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", tenFile);
            }
        }
    }
}