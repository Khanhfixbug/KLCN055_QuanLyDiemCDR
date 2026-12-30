using System;
using System.Web.Mvc;
using KLCN055_QuanLyDiemCDR.Areas.CNHP.Services;

namespace KLCN055_QuanLyDiemCDR.Areas.CNHP.Controllers
{
    public abstract class CNHPBaseController : Controller
    {
        /* ✅ KHAI BÁO MỘT LẦN DUY NHẤT tại đây — controller con KHÔNG khai báo lại */
        protected readonly IHocPhanService _hpSvc = new HocPhanService();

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

        /* Chốt quyền CNHP theo môn — dùng chung cho DeCuong/Template/HocPhan */
        protected void KiemTraQuyenHocPhan(int hocPhanId)
            => _hpSvc.KiemTraQuyenCNHP(hocPhanId, NguoiDungIdHienTai);

        protected override void OnActionExecuting(ActionExecutingContext filterContext)
        {
            var vt = VaiTroHienTai;
            bool laVaiTroWinForm =
                   vt.Equals("TBM", StringComparison.OrdinalIgnoreCase)
                || vt.Equals("BCNKhoa", StringComparison.OrdinalIgnoreCase);
            bool hopLe = Session["NguoiDungId"] != null
                && vt.Equals("CNHP", StringComparison.OrdinalIgnoreCase);
            if (!hopLe)
            {
                var thongBao = laVaiTroWinForm
                    ? "Vai trò TBM / BCN Khoa sử dụng bản desktop (WinForm)."
                    : "Phiên đăng nhập hết hạn hoặc không đủ quyền. Vui lòng đăng nhập lại.";
                if (filterContext.HttpContext.Request.IsAjaxRequest())
                {
                    filterContext.Result = Json(new { success = false, message = thongBao },
                                                JsonRequestBehavior.AllowGet);
                    return;
                }
                filterContext.Result = new RedirectResult(
                    laVaiTroWinForm ? "~/Account/DangNhap?loi=winform"
                                    : "~/Account/DangNhap");
                return;
            }
            base.OnActionExecuting(filterContext);
        }

        protected JsonResult ThatBai(string thongBao)
            => Json(new { success = false, message = thongBao });
    }
}