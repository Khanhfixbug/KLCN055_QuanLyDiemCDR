using System.Web.Mvc;

namespace KLCN055_QuanLyDiemCDR.Areas.BCN
{
    public class BCNAreaRegistration : AreaRegistration
    {
        public override string AreaName { get { return "BCN"; } }

        public override void RegisterArea(AreaRegistrationContext context)
        {
            context.MapRoute(
                "BCN_default",
                "BCN/{controller}/{action}/{id}",
                new { controller = "CTDT", action = "Index", id = UrlParameter.Optional });
        }
    }
}