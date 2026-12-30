using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Http;
using System.Web.Mvc;
using System.Web.Optimization;
using System.Web.Routing;

namespace KLCN055_QuanLyDiemCDR
{
    public class MvcApplication : System.Web.HttpApplication
    {
        protected void Application_Start()
        {
            OfficeOpenXml.ExcelPackage.License.SetNonCommercialOrganization("HUIT");
            AreaRegistration.RegisterAllAreas();
            GlobalConfiguration.Configure(WebApiConfig.Register);
            FilterConfig.RegisterGlobalFilters(GlobalFilters.Filters);
            RouteConfig.RegisterRoutes(RouteTable.Routes);
            BundleConfig.RegisterBundles(BundleTable.Bundles);
            KLCN055_QuanLyDiemCDR.Helpers.KhoiDongNong.Chay();   // dịch sẵn view và nạp EF ở luồng nền
            KLCN055_QuanLyDiemCDR.Areas.GiangVien.Services.EmailNhacHanTuDong.Khoi();   // email nhắc hạn nhập điểm (cần SMTP trong appsettings.local.config)
        }

        /// <summary>Lỗi không ai bắt: ghi App_Data/Logs (trang lỗi do customErrors trong Web.config hiển thị).</summary>
        protected void Application_Error()
        {
            var ex = Server.GetLastError();
            var http = ex as HttpException;
            if (ex != null && (http == null || http.GetHttpCode() >= 500))
                KLCN055_QuanLyDiemCDR.Helpers.LogHeThong.GhiLoi(ex, "Application_Error " + Request.RawUrl);
        }
    }
}
