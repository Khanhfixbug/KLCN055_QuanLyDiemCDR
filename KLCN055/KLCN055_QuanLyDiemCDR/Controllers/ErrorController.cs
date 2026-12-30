using System;
using System.Net;
using System.Web.Mvc;
using System.Web.Routing;

namespace KLCN055_QuanLyDiemCDR.Controllers
{
    public class ErrorController : Controller
    {
        // GET: /Error/Index - Lỗi chung (500)
        public ActionResult Index(string message = null)
        {
            ViewBag.ErrorMessage = message ?? "Đã xảy ra lỗi hệ thống. Vui lòng thử lại sau.";
            Response.StatusCode = 500;
            return View();
        }

        // GET: /Error/KhongTimThay - Lỗi 404
        public ActionResult KhongTimThay(string path = null)
        {
            ViewBag.Path = path;
            Response.StatusCode = 404;
            return View();
        }

        // GET: /Error/KhongDuQuyen - Lỗi 403
        public ActionResult KhongDuQuyen(string action = null)
        {
            ViewBag.Action = action;
            Response.StatusCode = 403;
            return View();
        }

        // GET: /Error/LoiHeThong - Lỗi hệ thống với logging
        public ActionResult LoiHeThong(string message = null, string returnUrl = null)
        {
            ViewBag.ErrorMessage = message ?? "Hệ thống đang gặp sự cố kỹ thuật.";
            ViewBag.ReturnUrl = returnUrl;
            Response.StatusCode = 500;

            // Ghi log nếu có message
            if (!string.IsNullOrEmpty(message))
            {
                try
                {
                    Helpers.LogHeThong.GhiLoi(new Exception(message), "ErrorController_LoiHeThong");
                }
                catch { /* Bỏ qua nếu ghi log lỗi */ }
            }

            return View("Index");
        }
    }
}