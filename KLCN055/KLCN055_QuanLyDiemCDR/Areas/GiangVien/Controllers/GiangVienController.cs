using System;
using System.Data.SqlClient;
using System.Web.Mvc;
using KLCN055_QuanLyDiemCDR.Data;
using KLCN055_QuanLyDiemCDR.Areas.GiangVien.Services;

namespace KLCN055_QuanLyDiemCDR.Areas.GiangVien.Controllers
{
    public class GiangVienController : GiangVienBaseController
    {
        private readonly IGiangVienService _svc = new GiangVienService();

        // GET: /GiangVien  – danh sách lớp tôi phụ trách
        public ActionResult Index()
        {
            ViewBag.HoTen = Session["HoTen"];
            // Cảnh báo hạn nhập điểm (quá hạn / còn <= 3 / <= 7 ngày) và thông báo gần nhất; lỗi thì bỏ qua, không chặn trang
            try
            {
                ViewBag.CanhBaoHan = DbHelper.Proc("sp_LayCanhBaoHanNhapDiem", new SqlParameter("@NguoiDungId", NguoiDungIdHienTai));
                var tb = DbHelper.Proc("sp_ThongBao_CuaNguoiDung", new SqlParameter("@NguoiDungId", NguoiDungIdHienTai), new SqlParameter("@ChiChuaDoc", false));
                tb.DefaultView.Sort = "NgayGui DESC";
                ViewBag.ThongBao = tb.DefaultView.ToTable();
            }
            catch (Exception ex) { KLCN055_QuanLyDiemCDR.Helpers.LogHeThong.GhiLoi(ex, "GiangVien_TrangChu"); }
            return View(_svc.LayDanhSachLop(NguoiDungIdHienTai));
        }

        // POST: đánh dấu một thông báo (hoặc tất cả khi không truyền thongBaoId) là đã đọc
        [HttpPost]
        public JsonResult DanhDauDaDoc(int? thongBaoId)
        {
            if (thongBaoId.HasValue)
                DbHelper.Exec("sp_ThongBao_DanhDaDoc", new SqlParameter("@ThongBaoId", thongBaoId.Value), new SqlParameter("@NguoiDungId", NguoiDungIdHienTai));
            else
                DbHelper.Sql("UPDATE ThongBaoNhacNho SET DaDoc = 1 WHERE NguoiDungId = @nd AND DaDoc = 0; SELECT @@ROWCOUNT", new SqlParameter("@nd", NguoiDungIdHienTai));
            return Json(new { success = true });
        }
    }
}