using System;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace KLCN055_QuanLyDiemCDR.Filters
{
    [AttributeUsage(AttributeTargets.Class | AttributeTargets.Method, Inherited = true, AllowMultiple = false)]
    public class PhanQuyenAttribute : AuthorizeAttribute
    {
        private readonly string[] _vaiTroChoPhep;

        /// <summary>True: nếu TBM/BCN Khoa vào nhầm khu web thì báo "dùng bản desktop".</summary>
        public bool GoiYWinForm { get; set; }

        public PhanQuyenAttribute(params string[] vaiTroChoPhep)
        {
            _vaiTroChoPhep = vaiTroChoPhep ?? new string[0];
        }

        private static string VaiTro(HttpContextBase ctx)
        {
            return ctx.Session == null ? "" : (ctx.Session["VaiTro"] as string ?? "");
        }

        protected override bool AuthorizeCore(HttpContextBase httpContext)
        {
            if (httpContext.Session == null || httpContext.Session["NguoiDungId"] == null)
                return false;
            var vt = VaiTro(httpContext);
            return _vaiTroChoPhep.Any(r => string.Equals(r, vt, StringComparison.OrdinalIgnoreCase));
        }

        protected override void HandleUnauthorizedRequest(AuthorizationContext filterContext)
        {
            var vt = VaiTro(filterContext.HttpContext);
            bool laWinForm = GoiYWinForm
                && (vt.Equals("TBM", StringComparison.OrdinalIgnoreCase)
                    || vt.Equals("BCNKhoa", StringComparison.OrdinalIgnoreCase));

            if (filterContext.HttpContext.Request.IsAjaxRequest())
            {
                filterContext.Result = new JsonResult
                {
                    Data = new
                    {
                        success = false,
                        message = laWinForm
                            ? "Vai trò TBM / BCN Khoa sử dụng bản desktop (WinForm)."
                            : "Phiên đăng nhập hết hạn hoặc không đủ quyền. Vui lòng đăng nhập lại."
                    },
                    JsonRequestBehavior = JsonRequestBehavior.AllowGet
                };
                return;
            }

            filterContext.Result = new RedirectResult(
                laWinForm ? "~/Account/DangNhap?loi=winform" : "~/Account/DangNhap");
        }
    }
}
