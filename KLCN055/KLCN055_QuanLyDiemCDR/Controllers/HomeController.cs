using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using KLCN055_QuanLyDiemCDR.Models;

namespace KLCN055_QuanLyDiemCDR.Controllers
{
    public class HomeController : Controller
    {
        public ActionResult Index()
        {
            if (Session["VaiTro"] != null)
            {
                return RedirectToAction("Index", "Home",
                    new { area = Session["VaiTro"].ToString() });
            }
            return RedirectToAction("DangNhap", "Account");
        }
    }
}