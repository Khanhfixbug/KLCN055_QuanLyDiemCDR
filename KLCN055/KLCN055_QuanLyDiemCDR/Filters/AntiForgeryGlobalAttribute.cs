using System;
using System.Web;
using System.Web.Helpers;
using System.Web.Mvc;

namespace KLCN055_QuanLyDiemCDR.Filters
{
    /// <summary>
    /// Chặn CSRF cho MỌI POST trong hệ thống.
    /// Nhận token ở 2 dạng:
    ///   (1) form ẩn __RequestVerificationToken (form submit thường)
    ///   (2) header X-Request-Verification-Token (AJAX: gv.post, cnhp.post, $.ajax)
    /// </summary>
    public class AntiForgeryGlobalAttribute : ActionFilterAttribute
    {
        public override void OnActionExecuting(ActionExecutingContext filterContext)
        {
            var req = filterContext.HttpContext.Request;

            if (string.Equals(req.HttpMethod, "POST", StringComparison.OrdinalIgnoreCase))
            {
                try
                {
                    string cookieToken = req.Cookies[AntiForgeryConfig.CookieName]?.Value;
                    string sentToken = req.Headers["X-Request-Verification-Token"]
                                       ?? req.Form["__RequestVerificationToken"];

                    if (string.IsNullOrEmpty(cookieToken) || string.IsNullOrEmpty(sentToken))
                        throw new HttpAntiForgeryException("Thiếu token CSRF.");

                    AntiForgery.Validate(cookieToken, sentToken);
                }
                catch
                {
                    filterContext.Result = new HttpStatusCodeResult(403,
                        "Yêu cầu bị từ chối: token bảo mật không hợp lệ. Hãy tải lại trang và thử lại.");
                    return;
                }
            }
            base.OnActionExecuting(filterContext);
        }
    }
}