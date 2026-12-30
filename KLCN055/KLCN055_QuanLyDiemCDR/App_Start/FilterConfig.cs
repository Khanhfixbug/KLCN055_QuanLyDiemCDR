using System.Web;
using System.Web.Mvc;

namespace KLCN055_QuanLyDiemCDR
{
    public class FilterConfig
    {
        public static void RegisterGlobalFilters(GlobalFilterCollection filters)
        {
            filters.Add(new HandleErrorAttribute());
            filters.Add(new KLCN055_QuanLyDiemCDR.Filters.AntiForgeryGlobalAttribute());   // chống CSRF cho mọi POST
            filters.Add(new KLCN055_QuanLyDiemCDR.Filters.BatBuocDoiMatKhauAttribute());
            filters.Add(new KLCN055_QuanLyDiemCDR.Filters.LamMoiVaiTroAttribute());   // nút chuyển vai trò luôn đúng với phân công hiện tại
        }
    }
}
