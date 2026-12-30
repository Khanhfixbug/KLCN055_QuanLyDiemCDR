using System.Web.Mvc;

namespace KLCN055_QuanLyDiemCDR.Areas.SinhVien
{
    public class SinhVienAreaRegistration : AreaRegistration
    {
        public override string AreaName => "SinhVien";

        public override void RegisterArea(AreaRegistrationContext context)
        {
            context.MapRoute(
                name: "SinhVien_default",
                url: "SinhVien/{action}/{id}",
                defaults: new { controller = "SinhVien", action = "Index", id = UrlParameter.Optional },
                namespaces: new[] { "KLCN055_QuanLyDiemCDR.Areas.SinhVien.Controllers" });
        }
    }
}