using System.Data.SqlClient;
using System.Net;
using System.Net.Http;
using System.Web.Http.Filters;
using KLCN055_QuanLyDiemCDR.Helpers;
using KLCN055_QuanLyDiemCDR.Repositories;

namespace KLCN055_QuanLyDiemCDR.Api.Security
{
    /// <summary>BusinessException và lỗi THROW của SQL (số lỗi từ 50000) thành 400 với thông điệp tiếng Việt; vi phạm khóa ngoại/trùng khóa (547, 2627, 2601) thành 409; lỗi khác thành 500 chung và ghi log.</summary>
    public class ApiExceptionFilter : ExceptionFilterAttribute
    {
        public override void OnException(HttpActionExecutedContext ctx)
        {
            var ex = ctx.Exception;
            var sql = ex as SqlException;
            if (ex is BusinessException || (sql != null && sql.Number >= 50000))
            {
                ctx.Response = ctx.Request.CreateResponse(HttpStatusCode.BadRequest, new { message = ex.Message });
                return;
            }
            if (sql != null && (sql.Number == 547 || sql.Number == 2627 || sql.Number == 2601))
            {
                ctx.Response = ctx.Request.CreateResponse(HttpStatusCode.Conflict, new { message = sql.Number == 547
                    ? "Dữ liệu đang được sử dụng ở nơi khác (hoặc không hợp lệ) nên không thể thực hiện thao tác này."
                    : "Dữ liệu bị trùng với bản ghi đã có." });
                return;
            }
            KLCN055_QuanLyDiemCDR.Helpers.LogHeThong.GhiLoi(ex, "Api");   // không trả chi tiết lỗi cho client
            ctx.Response = ctx.Request.CreateResponse(HttpStatusCode.InternalServerError, new { message = "Lỗi hệ thống." });
        }
    }
}
