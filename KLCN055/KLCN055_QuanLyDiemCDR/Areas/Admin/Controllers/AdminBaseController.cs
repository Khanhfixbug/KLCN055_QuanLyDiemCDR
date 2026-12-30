using System.Web.Mvc;

namespace KLCN055_QuanLyDiemCDR.Areas.Admin.Controllers
{
    /// <summary>
    /// Khu vực của Admin: chỉ có 2 chức năng — quản lý tài khoản và sao lưu/khôi phục CSDL.
    /// Admin không còn vào được các khu TBM/BCN/CNHP/Giảng viên (xem các *BaseController khác).
    /// </summary>
    // Sai vai trò: AJAX nhận JSON báo lỗi, trang thường về đăng nhập (không xóa phiên của vai trò khác)
    [KLCN055_QuanLyDiemCDR.Filters.PhanQuyen("Admin")]
    public abstract class AdminBaseController : Controller
    {
        protected int NguoiDungId { get { return Session["NguoiDungId"] as int? ?? 0; } }
        protected string VaiTroHienTai { get { return Session["VaiTro"] as string ?? ""; } }

        protected override void OnActionExecuting(ActionExecutingContext filterContext)
        {
            if (VaiTroHienTai != "Admin")
            {
                Session.Clear();
                filterContext.Result = RedirectToAction("DangNhap", "Account", new { area = "" });
                return;
            }
            base.OnActionExecuting(filterContext);
        }
    }
}
