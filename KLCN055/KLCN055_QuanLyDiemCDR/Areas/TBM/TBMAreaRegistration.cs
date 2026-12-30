using System.Web.Mvc;

namespace KLCN055_QuanLyDiemCDR.Areas.TBM
{
    public class TBMAreaRegistration : AreaRegistration
    {
        public override string AreaName { get { return "TBM"; } }
        public override void RegisterArea(AreaRegistrationContext context)
        {
            context.MapRoute("TBM_default", "TBM/{controller}/{action}/{id}",
                new { controller = "HocPhan", action = "TrangChu", id = UrlParameter.Optional });
        }
    }
}