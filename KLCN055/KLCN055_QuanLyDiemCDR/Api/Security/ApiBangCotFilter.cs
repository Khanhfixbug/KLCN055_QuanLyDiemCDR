using System;
using System.Data;
using System.Linq;
using System.Net.Http;
using System.Web.Http.Filters;

namespace KLCN055_QuanLyDiemCDR.Api.Security
{
    /// <summary>Kèm header X-Bang-Cot (tên cột + kiểu) cho phản hồi là DataTable để client dựng đủ cột kể cả khi 0 dòng.</summary>
    public class ApiBangCotFilter : ActionFilterAttribute
    {
        public override void OnActionExecuted(HttpActionExecutedContext ctx)
        {
            var oc = ctx.Response == null ? null : ctx.Response.Content as ObjectContent;
            var dt = oc == null ? null : oc.Value as DataTable;
            if (dt == null) return;
            ctx.Response.Headers.Add("X-Bang-Cot", string.Join("|", dt.Columns.Cast<DataColumn>()
                .Select(c => Uri.EscapeDataString(c.ColumnName) + ":" + Ma(c.DataType))));
        }

        private static string Ma(Type t)
        {
            if (t == typeof(int) || t == typeof(short) || t == typeof(byte)) return "i";
            if (t == typeof(long)) return "l";
            if (t == typeof(decimal) || t == typeof(double) || t == typeof(float)) return "d";
            if (t == typeof(bool)) return "b";
            if (t == typeof(DateTime)) return "t";
            return "s";
        }
    }
}
