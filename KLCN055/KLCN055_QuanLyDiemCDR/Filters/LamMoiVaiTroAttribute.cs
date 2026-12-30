using System;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace KLCN055_QuanLyDiemCDR.Filters
{
    /// <summary>Danh sách vai trò để chuyển trang (Session["VaiTroKhaDung"]) tính từ sp_DanhSachVaiTroCuaNguoiDung:
    /// vai trò chính + phụ, CNHP khi được phân chủ nhiệm học phần, Giảng viên mặc định.
    /// Làm mới tối đa mỗi 30 giây để việc phân CNHP / gán vai trò phụ hiện nút ngay, không cần đăng nhập lại.</summary>
    public class LamMoiVaiTroAttribute : ActionFilterAttribute
    {
        private static readonly TimeSpan ChuKy = TimeSpan.FromSeconds(30);

        public static void Nap(HttpSessionStateBase session, int nguoiDungId)
        {
            try
            {
                var dt = KLCN055_QuanLyDiemCDR.Data.DbHelper.Proc("sp_DanhSachVaiTroCuaNguoiDung", new SqlParameter("@NguoiDungId", nguoiDungId));
                session["VaiTroKhaDung"] = string.Join(",", dt.Rows.Cast<System.Data.DataRow>().Select(r => r["TenVaiTro"].ToString()));
                session["VaiTroLamMoiLuc"] = DateTime.UtcNow;
            }
            catch (Exception ex) { KLCN055_QuanLyDiemCDR.Helpers.LogHeThong.GhiLoi(ex, "LamMoiVaiTro"); }
        }

        public override void OnActionExecuting(ActionExecutingContext filterContext)
        {
            var session = filterContext.HttpContext.Session;
            if (session != null && !filterContext.IsChildAction && session["NguoiDungId"] is int)
            {
                var luc = session["VaiTroLamMoiLuc"] as DateTime?;
                if (!luc.HasValue || DateTime.UtcNow - luc.Value > ChuKy)
                    Nap(session, (int)session["NguoiDungId"]);
            }
            base.OnActionExecuting(filterContext);
        }
    }
}
