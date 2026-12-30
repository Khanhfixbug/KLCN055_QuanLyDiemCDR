using System;
using System.Web.Mvc;
using System.Web.Routing;

namespace KLCN055_QuanLyDiemCDR.Filters
{
    /// <summary>Sinh viên còn cờ BatBuocDoiMatKhau (Session["BatBuocDoiMK"]) chỉ được vào AccountController
    /// (thông tin cá nhân, đổi mật khẩu, đăng xuất); mọi trang khác chuyển về trang đổi mật khẩu.</summary>
    public class BatBuocDoiMatKhauAttribute : ActionFilterAttribute
    {
        public override void OnActionExecuting(ActionExecutingContext filterContext)
        {
            var session = filterContext.HttpContext.Session;
            if (session != null && session["BatBuocDoiMK"] != null && !filterContext.IsChildAction)
            {
                var controller = (filterContext.RouteData.Values["controller"] as string) ?? "";
                if (!controller.Equals("Account", StringComparison.OrdinalIgnoreCase))
                {
                    filterContext.Result = new RedirectToRouteResult(new RouteValueDictionary {
                        { "area", "" }, { "controller", "Account" }, { "action", "ThongTin" } });
                    return;
                }
            }
            base.OnActionExecuting(filterContext);
        }
    }
}
