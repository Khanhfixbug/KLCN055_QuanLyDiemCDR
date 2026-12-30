using System.Web.Mvc;

namespace KLCN055_QuanLyDiemCDR.Areas.BCNKhoa
{
    public class BCNKhoaAreaRegistration : AreaRegistration 
    {
        public override string AreaName 
        {
            get 
            {
                return "BCNKhoa";
            }
        }

        public override void RegisterArea(AreaRegistrationContext context)
        {
            context.MapRoute(
                "BCNKhoa_default",
                "BCNKhoa/{controller}/{action}/{id}",
                new { controller = "BCNKhoa", action = "Index", id = UrlParameter.Optional },
                namespaces: new[] { "KLCN055_QuanLyDiemCDR.Areas.BCNKhoa.Controllers" }
            );
        }
    }
}