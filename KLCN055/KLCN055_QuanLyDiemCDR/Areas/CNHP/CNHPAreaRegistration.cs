using System.Web.Mvc;

namespace KLCN055_QuanLyDiemCDR.Areas.CNHP
{
    public class CNHPAreaRegistration : AreaRegistration
    {
        public override string AreaName => "CNHP";

        public override void RegisterArea(AreaRegistrationContext context)
        {
            var ns = new[] { "KLCN055_QuanLyDiemCDR.Areas.CNHP.Controllers" };

            // (1) Route tương thích: link cũ /CNHP/CNHP... → chạy vào HomeController
            context.MapRoute(
                name: "CNHP_compat",
                url: "CNHP/CNHP/{action}/{id}",
                defaults: new { controller = "Home", action = "Index", id = UrlParameter.Optional },
                namespaces: ns);

            // (2) Route chính: /CNHP  hoặc  /CNHP/Home  → Home/Index
            context.MapRoute(
                name: "CNHP_default",
                url: "CNHP/{controller}/{action}/{id}",
                defaults: new { controller = "Home", action = "Index", id = UrlParameter.Optional },
                namespaces: ns);
        }
    }
}