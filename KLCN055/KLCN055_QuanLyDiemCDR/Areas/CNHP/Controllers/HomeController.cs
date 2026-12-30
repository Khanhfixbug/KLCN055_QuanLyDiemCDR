using KLCN055_QuanLyDiemCDR.Areas.CNHP.Services;
using System;
using System.Data.SqlClient;
using KLCN055_QuanLyDiemCDR.Data;
using System.Web.Mvc;

namespace KLCN055_QuanLyDiemCDR.Areas.CNHP.Controllers
{
    public class HomeController : CNHPBaseController
    {
        private readonly IHocPhanService _svc = new HocPhanService();

        public ActionResult Index()
        {
            bool laAdmin = VaiTroHienTai.Equals("Admin", StringComparison.OrdinalIgnoreCase);
            ViewBag.Title = "Trang chủ CNHP";
            ViewBag.DanhSachMon = _svc.LayDanhSach(null, laAdmin ? (int?)null : NguoiDungIdHienTai);
            // Việc duyệt điểm đang chờ CNHP: lớp GV đã chốt chờ tổng hợp, yêu cầu xin mở lại nhập điểm
            var dt = DbHelper.Sql(@"
                SELECT (SELECT COUNT(*) FROM LopHocPhan l JOIN HocPhan hp ON hp.HocPhanId = l.HocPhanId
                        WHERE l.TrangThaiDuyetDiem = 1 AND dbo.ufn_LaCNHPCuaHocPhan(@nd, hp.HocPhanId) = 1) AS SoLopChoTongHop,
                       (SELECT COUNT(*) FROM YeuCauMoLaiNhapDiem y JOIN LopHocPhan l ON l.LopHocPhanId = y.LopHocPhanId
                        JOIN HocPhan hp ON hp.HocPhanId = l.HocPhanId
                        WHERE y.TrangThai = 0 AND dbo.ufn_LaCNHPCuaHocPhan(@nd, hp.HocPhanId) = 1) AS SoYeuCauMoLai",
                new SqlParameter("@nd", NguoiDungIdHienTai));
            ViewBag.SoLopChoTongHop = Convert.ToInt32(dt.Rows[0]["SoLopChoTongHop"]);
            ViewBag.SoYeuCauMoLai = Convert.ToInt32(dt.Rows[0]["SoYeuCauMoLai"]);
            return View();
        }
    }
}