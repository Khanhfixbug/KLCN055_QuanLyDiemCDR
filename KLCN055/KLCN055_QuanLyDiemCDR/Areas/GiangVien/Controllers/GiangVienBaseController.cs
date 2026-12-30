using System;
using System.Web.Mvc;

namespace KLCN055_QuanLyDiemCDR.Areas.GiangVien.Controllers
{
    /// <summary>
    /// Base khu Giảng Viên: GV + CNHP (kiêm GV theo usecase) + Admin.
    /// TBM/BCN Khoa làm việc trên WinForm → báo rõ lý do.
    /// </summary>
    public abstract class GiangVienBaseController : Controller
    {
        protected int NguoiDungIdHienTai
        {
            get
            {
                var v = Session["NguoiDungId"];
                if (v == null) return -1;
                if (v is int i) return i;
                int id;
                return int.TryParse(v.ToString(), out id) ? id : -1;
            }
        }

        protected string VaiTroHienTai => Session["VaiTro"] as string ?? "";

        protected override void OnActionExecuting(ActionExecutingContext filterContext)
        {
            var vt = VaiTroHienTai;
            bool laWinForm = vt.Equals("TBM", StringComparison.OrdinalIgnoreCase)
                          || vt.Equals("BCNKhoa", StringComparison.OrdinalIgnoreCase);
            bool hopLe = Session["NguoiDungId"] != null
                && (vt.Equals("GiangVien", StringComparison.OrdinalIgnoreCase)
                 || vt.Equals("CNHP", StringComparison.OrdinalIgnoreCase));

            if (!hopLe)
            {
                var msg = laWinForm
                    ? "Vai trò TBM / BCN Khoa sử dụng bản desktop (WinForm)."
                    : "Phiên đăng nhập hết hạn hoặc không đủ quyền.";
                if (filterContext.HttpContext.Request.IsAjaxRequest())
                {
                    filterContext.Result = Json(new { success = false, message = msg },
                                                JsonRequestBehavior.AllowGet);
                    return;
                }
                filterContext.Result = new RedirectResult(
                    laWinForm ? "~/Account/DangNhap?loi=winform" : "~/Account/DangNhap");
                return;
            }
            base.OnActionExecuting(filterContext);
        }

        protected JsonResult ThatBai(string thongBao)
            => Json(new { success = false, message = thongBao });
    }
}