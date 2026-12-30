using System;
using System.Collections.Generic;
using System.Linq;
using Newtonsoft.Json;
using KLCN055_QuanLyDiemCDR.Areas.TBM.Data.DTOs;
using KLCN055_QuanLyDiemCDR.Areas.TBM.Data.Repositories;

namespace KLCN055_QuanLyDiemCDR.Areas.TBM.Services
{
    public class LopHocPhanImportService
    {
        private readonly LopHocPhanImportRepository _repo = new LopHocPhanImportRepository();

        /* CTĐT được phân công cho bộ môn của người đăng nhập */
        public List<ImportCTDTDto> LayDanhSachCTDT(int nguoiDungId)
        {
            var q = _repo.LayQuyen(nguoiDungId);
            return _repo.LayCTDTCuaBoMon(q.BoMonId, q.AdminOrBCN);
        }

        /* 12 học kỳ của CTĐT đã chọn: Học kỳ 1..8 và Học kỳ hè năm 1..4 (tự tạo học kỳ còn thiếu) */
        public List<ImportHocKyDto> LayHocKyTheoCTDT(int nguoiDungId, string maCTDT)
        {
            KiemTraCTDT(nguoiDungId, maCTDT);
            return _repo.LayHocKyTheoCTDT(maCTDT);
        }

        /* Xem trước: thủ tục chạy đủ kiểm tra (Mã HP trong CTĐT, khóa theo tên lớp, tên môn, số TC, số tiết, khoa,
           trùng mã lớp, giảng viên) rồi hoàn tác, nên kết quả xem trước khớp đúng lúc import thật */
        public ImportPreviewDto XemTruoc(int nguoiDungId, string maCTDT, List<LopHocPhanImportDto> rows)
        {
            KiemTraCTDT(nguoiDungId, maCTDT);
            rows = rows ?? new List<LopHocPhanImportDto>();
            var kq = new ImportPreviewDto
            {
                Rows = rows,
                Summary = new ImportPreviewSummaryDto { TongDongTrongFile = rows.Count }
            };
            if (rows.Count == 0) return kq;

            var db = _repo.ImportBangProc(nguoiDungId, null, maCTDT.Trim(), JsonConvert.SerializeObject(rows), true);
            for (int i = 0; i < rows.Count && i < db.Details.Count; i++)
            {
                var r = rows[i]; var d = db.Details[i];
                r.GhiChu = d.GhiChu;
                r.TenGVHeThong = d.TenGVHeThong ?? "";
                switch (d.TrangThai)
                {
                    // Giữ lý do của thủ tục (tên + tài khoản được phân công, trùng họ tên, không có tài khoản...)
                    case "OK": r.TrangThai = "Hợp lệ"; r.GhiChu = (d.GhiChu ?? "").Replace("Đã tạo lớp", "Sẽ tạo lớp"); break;
                    case "CHƯA PHÂN CÔNG": r.TrangThai = "Thiếu GV"; r.GhiChu = (d.GhiChu ?? "").Replace("Đã tạo lớp", "Sẽ tạo lớp"); kq.Summary.SoDongThieuGV++; break;
                    case "LỖI MÃ LỚP": r.TrangThai = "Trùng mã lớp"; kq.Summary.SoDongTrungMa++; break;
                    default: r.TrangThai = "Không hợp lệ"; kq.Summary.SoDongBoQua++; break;
                }
            }
            kq.Summary.SoDongHopLe = rows.Count(r => r.TrangThai == "Hợp lệ" || r.TrangThai == "Thiếu GV");
            return kq;
        }

        /* Import chính thức: thủ tục kiểm tra lại toàn bộ trong một giao dịch */
        public ImportKetQuaDto Import(int nguoiDungId, int hocKyId, string maCTDT, List<LopHocPhanImportDto> rows)
        {
            if (hocKyId <= 0)
                throw new Exception("Vui lòng chọn học kỳ.");
            KiemTraCTDT(nguoiDungId, maCTDT);
            if (rows == null || rows.Count == 0)
                throw new Exception("Không có dòng nào để import.");
            return _repo.ImportBangProc(nguoiDungId, hocKyId, maCTDT.Trim(), JsonConvert.SerializeObject(rows), false);
        }

        private void KiemTraCTDT(int nguoiDungId, string maCTDT)
        {
            if (string.IsNullOrWhiteSpace(maCTDT))
                throw new Exception("Vui lòng chọn chương trình đào tạo.");

            var ds = LayDanhSachCTDT(nguoiDungId);
            if (!ds.Any(x => string.Equals(x.MaCTDT, maCTDT.Trim(), StringComparison.OrdinalIgnoreCase)))
                throw new Exception("CTĐT này chưa được phân công cho bộ môn của bạn.");
        }
    }
}
