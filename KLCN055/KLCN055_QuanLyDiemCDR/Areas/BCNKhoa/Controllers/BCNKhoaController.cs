using System.Web.Mvc;
namespace KLCN055_QuanLyDiemCDR.Areas.BCNKhoa.Controllers
{
    public class BCNKhoaController : Controller
    {
        protected override void OnActionExecuting(ActionExecutingContext filterContext)
        {
            if (Session["VaiTro"] == null || Session["VaiTro"].ToString() != "BCNKhoa")
            {
                filterContext.Result = new RedirectResult("~/Account/DangNhap");
                return;
            }
            base.OnActionExecuting(filterContext);
        }

        public ActionResult Index()
        {
            ViewBag.Title = "Trang chủ";
            ViewBag.TongSoHocPhan = 0;
            ViewBag.TyLeDatCDR = 0;
            ViewBag.SoHocPhanCanhBao = 0;
            ViewBag.DanhSachBoMon = null;

            return View();
        }
    }
}