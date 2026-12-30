using System;
using System.Data;
using System.Data.SqlClient;
using System.Web.Mvc;
using KLCN055_QuanLyDiemCDR.Areas.BCN.Data.Repositories;
using KLCN055_QuanLyDiemCDR.Areas.TBM.Data.DTOs;
using KLCN055_QuanLyDiemCDR.Data; // 👈 DbHelper của project WEB (đã tự quản lý kết nối)

namespace KLCN055_QuanLyDiemCDR.Areas.BCN.Controllers
{
    public class DeCuongController : BCNBaseController
    {
        private readonly BCNRepository _r = new BCNRepository();

        public ActionResult Index(string trangThai)
        {
            ViewBag.TrangThaiLoc = trangThai ?? "";
            return View(_r.LayDanhSachDeCuong(NguoiDungId, string.IsNullOrEmpty(trangThai) ? null : trangThai));
        }

        // 👉 ACTION XEM CHI TIẾT ĐỀ CƯƠNG (dùng DbHelper - không đụng ConnectionString)
        public ActionResult ChiTietDeCuong(int deCuongId)
        {
            try
            {
                // BƯỚC 1: Lấy MaHocPhan từ DeCuongId
                DataTable dtMa = DbHelper.Sql(
                    @"SELECT hp.MaHocPhan, c.MaCTDT
                      FROM DeCuongHocPhan dc 
                      JOIN HocPhan hp ON hp.HocPhanId = dc.HocPhanId 
                      JOIN ChuongTrinhDaoTao c ON c.CTDTId = hp.CTDTId
                      WHERE dc.DeCuongId = @dc",
                    new SqlParameter("@dc", deCuongId));

                if (dtMa == null || dtMa.Rows.Count == 0)
                {
                    TempData["Loi"] = "Không tìm thấy đề cương.";
                    return RedirectToAction("Index");
                }
                string maHP = dtMa.Rows[0]["MaHocPhan"].ToString();

                // BƯỚC 2: Gọi SP trả về nhiều bảng (giống hệt bên TBM đang dùng)
                DataSet ds = DbHelper.ProcDataSet("sp_TBM_ChiTietDeCuongDuyet",
                    new SqlParameter("@NguoiDungId", NguoiDungId),
                    new SqlParameter("@MaHocPhan", maHP),
                    new SqlParameter("@MaCTDT", dtMa.Rows[0]["MaCTDT"].ToString()));

                ViewBag.ChiTiet = ds;
                return View();
            }
            catch (Exception ex)
            {
                TempData["Loi"] = "Lỗi tải chi tiết: " + ex.Message;
                return RedirectToAction("Index");
            }
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Duyet(int DeCuongId, string GhiChu, string trangThaiLoc)
        {
            try { _r.DuyetDeCuong(NguoiDungId, DeCuongId, GhiChu); TempData["ThongBao"] = "Đã PHÊ DUYỆT CHÍNH THỨC đề cương."; }
            catch (Exception ex) { TempData["Loi"] = ex.Message; }
            return RedirectToAction("Index", new { trangThai = trangThaiLoc });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult TuChoi(int DeCuongId, string LyDo, string trangThaiLoc)
        {
            try { _r.TuChoiDeCuong(NguoiDungId, DeCuongId, LyDo); TempData["ThongBao"] = "Đã từ chối đề cương."; }
            catch (Exception ex) { TempData["Loi"] = ex.Message; }
            return RedirectToAction("Index", new { trangThai = trangThaiLoc });
        }
    }
}