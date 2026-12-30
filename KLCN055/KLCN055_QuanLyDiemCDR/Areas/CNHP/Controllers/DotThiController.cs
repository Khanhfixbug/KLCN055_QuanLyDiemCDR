using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using KLCN055_QuanLyDiemCDR.Areas.CNHP.Data.Repositories;
using KLCN055_QuanLyDiemCDR.Areas.CNHP.Services;
using KLCN055_QuanLyDiemCDR.Helpers;
using KLCN055_QuanLyDiemCDR.Repositories;
using Newtonsoft.Json;

namespace KLCN055_QuanLyDiemCDR.Areas.CNHP.Controllers
{
    /// <summary>CNHP quản lý điểm thi tập trung trắc nghiệm: điểm tối đa từng CLO, tải bảng điểm, cấm thi, gửi TBM.</summary>
    public class DotThiController : CNHPBaseController
    {
        private readonly DotThiRepository _r = new DotThiRepository();

        public ActionResult Index()
        {
            try
            {
                ViewBag.UngVien = _r.UngVien(NguoiDungIdHienTai);
                return View(_r.DanhSach(NguoiDungIdHienTai, 0));
            }
            catch (BusinessException ex)
            {
                TempData["Loi"] = ex.Message;
                return RedirectToAction("Index", "Home", new { area = "CNHP" });
            }
        }

        public ActionResult ChiTiet(int id)
        {
            try { return View(_r.ChiTiet(id, NguoiDungIdHienTai)); }
            catch (BusinessException ex) { TempData["Loi"] = ex.Message; return RedirectToAction("Index"); }
        }

        /// <summary>Không ai bấm "tạo đợt thi" riêng — CNHP chỉ tải file điểm từ phần mềm thi lên; đợt thi (nếu chưa có) được tạo ngầm ngay khi tải file đầu tiên.
        /// Học phần + học kỳ lấy từ ô "Mã học phần / Học kỳ / Năm học" đầu file, nên một file sửa các ô đó là dùng được cho học phần khác.</summary>
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult TaiFile(HttpPostedFileBase file)
        {
            int id; BangDiemThi doc;
            try
            {
                doc = DocFile(file);
                if (string.IsNullOrWhiteSpace(doc.MaHocPhan) || doc.HocKy == null || string.IsNullOrWhiteSpace(doc.NamHoc))
                    throw new BusinessException("File chưa ghi đủ Mã học phần, Học kỳ, Năm học ở đầu file (nhãn ở một ô, giá trị ở ô bên phải).");
                var uv = _r.UngVien(NguoiDungIdHienTai).AsEnumerable().FirstOrDefault(r =>
                    string.Equals(r["MaHocPhan"].ToString().Trim(), doc.MaHocPhan.Trim(), StringComparison.OrdinalIgnoreCase)
                    && Convert.ToInt32(r["HocKy"]) == doc.HocKy.Value
                    && string.Equals(r["NamHoc"].ToString().Trim(), doc.NamHoc.Trim(), StringComparison.OrdinalIgnoreCase));
                if (uv == null)
                    throw new BusinessException($"Học phần {doc.MaHocPhan} HK{doc.HocKy} {doc.NamHoc} trong file không nằm trong danh sách học phần thi tập trung bạn chủ nhiệm (kiểm tra mã học phần, học kỳ, năm học, hoặc học phần chưa có lớp trong học kỳ đó).");
                KiemTraLop(doc, SinhVienCua(uv));
                id = LayHoacTaoDot(uv);
            }
            catch (BusinessException ex) { TempData["Loi"] = ex.Message; return RedirectToAction("Index"); }

            return Chay(id, null, () => NhapTuFile(id, doc));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult TaiLen(int HocPhanId, int HocKyId, HttpPostedFileBase file)
        {
            int id; BangDiemThi doc;
            try
            {
                var uv = _r.UngVien(NguoiDungIdHienTai).AsEnumerable()
                    .FirstOrDefault(r => Convert.ToInt32(r["HocPhanId"]) == HocPhanId && Convert.ToInt32(r["HocKyId"]) == HocKyId);
                if (uv == null) throw new BusinessException("Học phần/học kỳ không hợp lệ.");
                doc = DocFile(file);
                KiemTraKhop(doc, uv["MaHocPhan"].ToString(), Convert.ToInt32(uv["HocKy"]), uv["NamHoc"].ToString());
                KiemTraLop(doc, SinhVienCua(uv));
                id = LayHoacTaoDot(uv);
            }
            catch (BusinessException ex) { TempData["Loi"] = ex.Message; return RedirectToAction("Index"); }

            return Chay(id, null, () => NhapTuFile(id, doc));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult NhapDiem(int id, HttpPostedFileBase file)
            => Chay(id, null, () =>
            {
                var doc = DocFile(file);
                var dau = _r.ChiTiet(id, NguoiDungIdHienTai).Tables[0].Rows[0];
                KiemTraKhop(doc, dau["MaHocPhan"].ToString(), Convert.ToInt32(dau["HocKy"]), dau["NamHoc"].ToString());
                KiemTraLop(doc, _r.DanhSachSV(id, NguoiDungIdHienTai));
                NhapTuFile(id, doc);
            });

        private DataTable SinhVienCua(DataRow uv)
            => _r.MauHocPhan(NguoiDungIdHienTai, Convert.ToInt32(uv["HocPhanId"]), Convert.ToInt32(uv["HocKyId"])).Tables[2];

        /// <summary>Cột "Lớp học phần" (nếu ghi) phải đúng lớp sinh viên đăng ký. Kiểm tra trước khi tạo đợt thi.</summary>
        private static void KiemTraLop(BangDiemThi doc, DataTable sinhVien)
        {
            if (doc.LopTheoSV.Count == 0) return;
            var dung = new HashSet<string>(sinhVien.AsEnumerable()
                .Select(r => r["MaSV"].ToString().Trim() + "|" + r["MaLopHP"].ToString().Trim()), StringComparer.OrdinalIgnoreCase);
            var sai = doc.LopTheoSV.Where(kv => !dung.Contains(kv.Key.Trim() + "|" + kv.Value.Trim()))
                .Take(5).Select(kv => kv.Key + " (" + kv.Value + ")").ToList();
            if (sai.Count > 0)
                throw new BusinessException("Sinh viên không thuộc lớp học phần ghi trong file (hoặc không thuộc học phần/học kỳ này): " + string.Join(", ", sai) + ".");
        }

        private int LayHoacTaoDot(DataRow uv)
            => uv["DotThiId"] == DBNull.Value
                ? _r.Tao(NguoiDungIdHienTai, Convert.ToInt32(uv["HocPhanId"]), Convert.ToInt32(uv["HocKyId"]), null)
                : Convert.ToInt32(uv["DotThiId"]);

        private static BangDiemThi DocFile(HttpPostedFileBase file)
        {
            if (file == null || file.ContentLength == 0) throw new BusinessException("Hãy chọn file Excel bảng điểm.");
            if (!file.FileName.EndsWith(".xlsx", StringComparison.OrdinalIgnoreCase))
                throw new BusinessException("Chỉ nhận file Excel .xlsx.");
            return DotThiExcel.DocBangDiem(file.InputStream);
        }

        /// <summary>File có ghi thông tin học phần/học kỳ thì phải khớp nơi tải lên (tránh tải nhầm file học phần khác).</summary>
        private static void KiemTraKhop(BangDiemThi doc, string maHocPhan, int hocKy, string namHoc)
        {
            if (!string.IsNullOrWhiteSpace(doc.MaHocPhan) && !string.Equals(doc.MaHocPhan.Trim(), maHocPhan.Trim(), StringComparison.OrdinalIgnoreCase))
                throw new BusinessException($"File ghi mã học phần {doc.MaHocPhan}, nhưng đang tải lên học phần {maHocPhan}.");
            if ((doc.HocKy != null && doc.HocKy.Value != hocKy)
                || (!string.IsNullOrWhiteSpace(doc.NamHoc) && !string.Equals(doc.NamHoc.Trim(), namHoc.Trim(), StringComparison.OrdinalIgnoreCase)))
                throw new BusinessException($"File ghi HK{doc.HocKy} {doc.NamHoc}, nhưng đang tải lên HK{hocKy} {namHoc}.");
        }

        private void NhapTuFile(int id, BangDiemThi doc)
        {
            var toiDa = doc.ToiDa;
            string camThiJson = doc.CamThiJson, json = doc.Json;

            // File có khối "CLO / Điểm tối đa" thì lấy luôn thang điểm từng CLO từ file
            if (toiDa.Count > 0)
            {
                var clo = _r.ChiTiet(id, NguoiDungIdHienTai).Tables[1].AsEnumerable().ToList();
                var khongThuoc = toiDa.Keys.Where(k => !clo.Any(r => string.Equals(r["MaCLO"].ToString(), k, StringComparison.OrdinalIgnoreCase))).ToList();
                if (khongThuoc.Count > 0) throw new BusinessException("File có CLO không thuộc học phần: " + string.Join(", ", khongThuoc) + ".");
                var ds = clo.Select(r => new
                {
                    CLOId = Convert.ToInt32(r["CLOId"]),
                    DiemToiDa = toiDa.ContainsKey(r["MaCLO"].ToString()) ? toiDa[r["MaCLO"].ToString()] : 0m
                });
                _r.LuuThangDiem(id, NguoiDungIdHienTai, JsonConvert.SerializeObject(ds));
            }

            if (toiDa.Count == 0 && Convert.ToDecimal(_r.ChiTiet(id, NguoiDungIdHienTai).Tables[0].Rows[0]["TongDiemToiDa"]) <= 0)
                throw new BusinessException("File chưa có khối câu hỏi (dòng CLO và dòng Điểm tối đa phía trên tiêu đề) nên chưa biết điểm tối đa từng CLO.");

            // Cột Ghi chú của file là nguồn danh sách cấm thi (thay danh sách cũ); file không có cột này thì giữ nguyên
            if (camThiJson != null) _r.LuuCamThi(id, NguoiDungIdHienTai, camThiJson);

            int soSV = _r.NhapDiem(id, NguoiDungIdHienTai, json);
            TempData["ThongBao"] = "Đã nhập điểm của " + soSV + " sinh viên" + (toiDa.Count > 0 ? " và cập nhật điểm tối đa từng CLO theo file." : ".");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult LuuCamThi(int id, string DanhSach)
        {
            return Chay(id, "Đã lưu danh sách cấm thi.", () =>
            {
                // Mỗi dòng: MSSV [, ghi chú]
                var ds = (DanhSach ?? "").Split(new[] { '\r', '\n' }, StringSplitOptions.RemoveEmptyEntries)
                    .Select(d => d.Split(new[] { ',' }, 2))
                    .Select(p => new { MaSV = p[0].Trim(), GhiChu = p.Length > 1 ? p[1].Trim() : "" });
                _r.LuuCamThi(id, NguoiDungIdHienTai, JsonConvert.SerializeObject(ds));
            });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult GuiTBM(int id, string GhiChu)
            => Chay(id, "Đã gửi đợt thi cho TBM duyệt.", () => _r.GuiTBM(id, NguoiDungIdHienTai, GhiChu));

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult RutLai(int id)
            => Chay(id, "Đã rút lại, đợt thi quay về trạng thái đang nhập.", () => _r.RutLai(id, NguoiDungIdHienTai));

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Xoa(int id)
        {
            try
            {
                _r.Xoa(id, NguoiDungIdHienTai);
                TempData["ThongBao"] = "Đã xóa đợt thi.";
                return RedirectToAction("Index");
            }
            catch (BusinessException ex) { TempData["Loi"] = ex.Message; return RedirectToAction("ChiTiet", new { id }); }
        }

        public ActionResult XuatTongHop(int id)
        {
            try
            {
                var ct = _r.ChiTiet(id, NguoiDungIdHienTai);
                return File(DotThiExcel.XuatTongHop(ct, _r.KetQuaTongHop(id, NguoiDungIdHienTai)),
                    DotThiHelper.Excel, "TongHopDiemThi_" + ct.Tables[0].Rows[0]["MaHocPhan"] + ".xlsx");
            }
            catch (BusinessException ex) { TempData["Loi"] = ex.Message; return RedirectToAction("ChiTiet", new { id }); }
        }

        private ActionResult Chay(int id, string thongBao, Action viec)
        {
            try
            {
                viec();
                if (thongBao != null) TempData["ThongBao"] = thongBao;
            }
            catch (BusinessException ex) { TempData["Loi"] = ex.Message; }
            return RedirectToAction("ChiTiet", new { id });
        }
    }
}
