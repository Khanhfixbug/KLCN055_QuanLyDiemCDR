using System.Web.Mvc;

namespace KLCN055_QuanLyDiemCDR.Areas.TBM.Controllers
{
    // Sai vai trò: AJAX nhận JSON báo lỗi, trang thường về đăng nhập (không xóa phiên của vai trò khác)
    [KLCN055_QuanLyDiemCDR.Filters.PhanQuyen("TBM")]
    public abstract class TBMBaseController : Controller
    {
        protected int NguoiDungId { get { return Session["NguoiDungId"] as int? ?? 0; } }
        protected string VaiTro { get { return Session["VaiTro"] as string ?? ""; } }

        protected override void OnActionExecuting(ActionExecutingContext filterContext)
        {
            if (VaiTro != "TBM")
            {
                Session.Clear();
                filterContext.Result = RedirectToAction("DangNhap", "Account", new { area = "" });
                return;
            }
            base.OnActionExecuting(filterContext);
        }
    }
}