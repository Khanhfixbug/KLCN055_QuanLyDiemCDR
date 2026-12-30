using System;
using System.Data.SqlClient;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Web.Http.Controllers;
using System.Web.Http.Filters;
using KLCN055_QuanLyDiemCDR.Data;

namespace KLCN055_QuanLyDiemCDR.Api.Security
{
    public sealed class NguoiDungApi
    {
        public int NguoiDungId;
        public string TaiKhoan;
        public string HoTen;
        public string VaiTro;
        public int? KhoaId;
    }

    /// <summary>
    /// Bắt buộc token Bearer hợp lệ. Mỗi yêu cầu đọc lại tài khoản từ CSDL (khóa tài khoản / đổi vai trò có hiệu lực ngay);
    /// vai trò lấy từ CSDL, không tin vai trò trong token. Roles rỗng = mọi vai trò đã đăng nhập; nhiều vai trò cách nhau dấu phẩy.
    /// </summary>
    [AttributeUsage(AttributeTargets.Class | AttributeTargets.Method, AllowMultiple = false)]
    public class ApiAuthorizeAttribute : AuthorizationFilterAttribute
    {
        public string Roles { get; set; }

        public override void OnAuthorization(HttpActionContext ctx)
        {
            if (ctx.ActionDescriptor.GetCustomAttributes<System.Web.Http.AllowAnonymousAttribute>().Any()
                || ctx.ControllerContext.ControllerDescriptor.GetCustomAttributes<System.Web.Http.AllowAnonymousAttribute>().Any())
                return;

            var auth = ctx.Request.Headers.Authorization;
            TokenInfo info;
            if (auth == null || !string.Equals(auth.Scheme, "Bearer", StringComparison.OrdinalIgnoreCase)
                || !TokenService.KiemTra(auth.Parameter, out info))
            {
                ctx.Response = Tra(ctx, HttpStatusCode.Unauthorized, "Chưa đăng nhập hoặc phiên đã hết hạn.");
                return;
            }

            var dt = DbHelper.Sql(
                @"SELECT nd.NguoiDungId, nd.TaiKhoan, nd.HoTen, vt.TenVaiTro, nd.KhoaId
                  FROM NguoiDung nd JOIN VaiTro vt ON vt.VaiTroId = nd.VaiTroId
                  WHERE nd.NguoiDungId = @id AND nd.TrangThai = 1",
                new SqlParameter("@id", info.NguoiDungId));
            if (dt.Rows.Count == 0)
            {
                ctx.Response = Tra(ctx, HttpStatusCode.Unauthorized, "Tài khoản không còn hiệu lực.");
                return;
            }
            var r = dt.Rows[0];
            var nd = new NguoiDungApi
            {
                NguoiDungId = Convert.ToInt32(r["NguoiDungId"]),
                TaiKhoan = Convert.ToString(r["TaiKhoan"]),
                HoTen = Convert.ToString(r["HoTen"]),
                VaiTro = (Convert.ToString(r["TenVaiTro"]) ?? "").Trim(),
                KhoaId = DbHelper.I(r["KhoaId"])
            };

            if (!string.IsNullOrWhiteSpace(Roles))
            {
                var duoc = Roles.Split(',').Select(x => x.Trim()).Where(x => x.Length > 0);
                if (!duoc.Contains(nd.VaiTro, StringComparer.OrdinalIgnoreCase))
                {
                    ctx.Response = Tra(ctx, HttpStatusCode.Forbidden, "Bạn không có quyền thực hiện chức năng này.");
                    return;
                }
            }
            ctx.Request.Properties["nguoidung"] = nd;
        }

        private static HttpResponseMessage Tra(HttpActionContext ctx, HttpStatusCode ma, string thongDiep)
        {
            return ctx.Request.CreateResponse(ma, new { message = thongDiep });
        }
    }
}
