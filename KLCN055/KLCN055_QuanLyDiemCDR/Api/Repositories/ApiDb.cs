using System;
using System.Data;
using System.Data.SqlClient;
using KLCN055_QuanLyDiemCDR.Data;
using Newtonsoft.Json.Linq;

namespace KLCN055_QuanLyDiemCDR.Api.Repositories
{
    /// <summary>
    /// Chạy câu SQL / thủ tục CỐ ĐỊNH nằm trong mã server. Client chỉ gửi giá trị tham số trong thân JSON:
    /// chỉ những tên có trong danh sách <c>ten</c> mới được gắn (khóa JSON không phân biệt hoa thường, ứng với @ten trong SQL),
    /// thiếu hoặc null thành DBNull. Tham số cần lấy từ người gọi (mã người dùng, khoa) truyền qua <c>them</c>, không bao giờ từ client.
    /// </summary>
    public static class ApiDb
    {
        public static SqlParameter[] ThamSo(JObject b, string[] ten, params SqlParameter[] them)
        {
            var ds = new System.Collections.Generic.List<SqlParameter>();
            if (ten != null)
                foreach (var t in ten)
                {
                    JToken v = null;
                    if (b != null) b.TryGetValue(t, StringComparison.OrdinalIgnoreCase, out v);
                    ds.Add(new SqlParameter("@" + t, GiaTri(v)));
                }
            if (them != null) ds.AddRange(them);
            return ds.ToArray();
        }

        public static object GiaTri(JToken v)
        {
            if (v == null) return DBNull.Value;
            switch (v.Type)
            {
                case JTokenType.Null:
                case JTokenType.Undefined: return DBNull.Value;
                case JTokenType.Integer: { var l = (long)v; return l >= int.MinValue && l <= int.MaxValue ? (object)(int)l : l; }
                case JTokenType.Float: return (decimal)v;
                case JTokenType.Boolean: return (bool)v;
                case JTokenType.Date: return (DateTime)v;
                case JTokenType.String: return (string)v;
                default: return v.ToString(Newtonsoft.Json.Formatting.None);
            }
        }

        public static DataTable Bang(string sql, JObject b, string[] ten, params SqlParameter[] them)
        {
            return DbHelper.Sql(sql, ThamSo(b, ten, them));
        }

        public static DataTable Proc(string sp, JObject b, string[] ten, params SqlParameter[] them)
        {
            return DbHelper.Proc(sp, ThamSo(b, ten, them));
        }

        public static string[] T(params string[] ten) { return ten; }
    }
}
