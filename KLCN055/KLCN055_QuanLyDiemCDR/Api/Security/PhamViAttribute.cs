using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Web.Http.Controllers;
using System.Web.Http.Filters;
using KLCN055_QuanLyDiemCDR.Data;

namespace KLCN055_QuanLyDiemCDR.Api.Security
{
    /// <summary>
    /// Giới hạn dữ liệu ĐỌC theo khoa / bộ môn của người gọi (Admin: không giới hạn; TBM: bộ môn của mình; vai trò khác: khoa của mình).
    ///   Tham = tên tham số (đối số action hoặc chuỗi truy vấn) chứa id/mã cần kiểm tra -> không thuộc phạm vi thì 403.
    ///   Cot  = tên cột của DataTable trả về; dòng có giá trị ngoài phạm vi bị bỏ (giá trị 0 hoặc rỗng giữ lại: dòng "-- Chưa chọn --").
    /// Loai: ctdt, ctdtma, hocphan, hocphanma, clo, lop, lopma, dc (đề cương), phancong, giangvien, nguoidung, bomon.
    /// </summary>
    [AttributeUsage(AttributeTargets.Method, AllowMultiple = true)]
    public class PhamViAttribute : ActionFilterAttribute
    {
        public string Loai { get; set; }
        public string Tham { get; set; }
        public string Cot { get; set; }

        private static NguoiDungApi NguoiDungCua(HttpRequestMessage req)
        {
            object o;
            return req.Properties.TryGetValue("nguoidung", out o) ? o as NguoiDungApi : null;
        }

        private static bool LaAdmin(NguoiDungApi nd) { return string.Equals(nd.VaiTro, "Admin", StringComparison.OrdinalIgnoreCase); }

        public override void OnActionExecuting(HttpActionContext ctx)
        {
            if (Tham == null) return;
            var nd = NguoiDungCua(ctx.Request);
            if (nd == null || LaAdmin(nd)) return;

            string v = null;
            foreach (var kv in ctx.ActionArguments)
                if (string.Equals(kv.Key, Tham, StringComparison.OrdinalIgnoreCase) && kv.Value != null) v = Convert.ToString(kv.Value);
            if (v == null)
                foreach (var kv in ctx.Request.GetQueryNameValuePairs())
                    if (string.Equals(kv.Key, Tham, StringComparison.OrdinalIgnoreCase)) v = kv.Value;

            if (v == null || !PhamViTap.Lay(Loai, nd).Contains(v.Trim()))
                ctx.Response = ctx.Request.CreateResponse(HttpStatusCode.Forbidden, new { message = "Dữ liệu này không thuộc khoa/bộ môn của bạn." });
        }

        public override void OnActionExecuted(HttpActionExecutedContext ctx)
        {
            if (Cot == null || ctx.Response == null) return;
            var nd = NguoiDungCua(ctx.Request);
            if (nd == null || LaAdmin(nd)) return;
            var oc = ctx.Response.Content as ObjectContent;
            var dt = oc == null ? null : oc.Value as DataTable;
            if (dt == null || !dt.Columns.Contains(Cot)) return;

            var tap = PhamViTap.Lay(Loai, nd);
            for (int i = dt.Rows.Count - 1; i >= 0; i--)
            {
                var v = Convert.ToString(dt.Rows[i][Cot]);
                v = v == null ? "" : v.Trim();
                if (v == "" || v == "0") continue;
                if (!tap.Contains(v)) dt.Rows.RemoveAt(i);
            }
        }
    }

    /// <summary>Tập id/mã nằm trong phạm vi của người gọi (một truy vấn cho mỗi loại).</summary>
    public static class PhamViTap
    {
        private const string HP = @"SELECT hp.HocPhanId FROM HocPhan hp JOIN ChuongTrinhDaoTao c ON c.CTDTId = hp.CTDTId
                                    WHERE (hp.KhoaQuanLyMonHocId = @k OR c.KhoaQuanLyCTDTId = @k) AND (@tbm = 0 OR hp.BoMonId = @bm)";

        public static HashSet<string> Lay(string loai, NguoiDungApi nd)
        {
            string sql;
            switch (loai)
            {
                case "ctdt": sql = "SELECT CTDTId FROM ChuongTrinhDaoTao WHERE KhoaQuanLyCTDTId = @k"; break;
                case "ctdtma": sql = "SELECT MaCTDT FROM ChuongTrinhDaoTao WHERE KhoaQuanLyCTDTId = @k"; break;
                case "hocphan": sql = HP; break;
                case "hocphanma": sql = "SELECT h.MaHocPhan FROM HocPhan h WHERE h.HocPhanId IN (" + HP + ")"; break;
                case "clo": sql = "SELECT CLOId FROM CLO WHERE HocPhanId IN (" + HP + ")"; break;
                case "lop": sql = "SELECT LopHocPhanId FROM LopHocPhan WHERE HocPhanId IN (" + HP + ")"; break;
                case "lopma": sql = "SELECT MaLopHP FROM LopHocPhan WHERE HocPhanId IN (" + HP + ")"; break;
                case "dc": sql = "SELECT DeCuongId FROM DeCuongHocPhan WHERE HocPhanId IN (" + HP + ")"; break;
                case "phancong": sql = "SELECT pc.PhanCongId FROM PhanCongGiangDay pc JOIN LopHocPhan l ON l.LopHocPhanId = pc.LopHocPhanId WHERE l.HocPhanId IN (" + HP + ")"; break;
                case "giangvien":
                    sql = @"SELECT g.GiangVienId FROM GiangVien g JOIN NguoiDung n ON n.NguoiDungId = g.NguoiDungId LEFT JOIN BoMon b ON b.BoMonId = g.BoMonId
                            WHERE (@tbm = 1 AND g.BoMonId = @bm) OR (@tbm = 0 AND ISNULL(n.KhoaId, b.KhoaId) = @k)";
                    break;
                case "nguoidung": sql = "SELECT NguoiDungId FROM NguoiDung WHERE KhoaId = @k"; break;
                case "bomon": sql = "SELECT BoMonId FROM BoMon WHERE (@tbm = 1 AND BoMonId = @bm) OR (@tbm = 0 AND KhoaId = @k)"; break;
                default: throw new InvalidOperationException("Loại phạm vi không hợp lệ: " + loai);
            }
            bool tbm = string.Equals(nd.VaiTro, "TBM", StringComparison.OrdinalIgnoreCase);
            object bm = DBNull.Value;
            if (tbm)
            {
                var d = DbHelper.Sql("SELECT BoMonId FROM GiangVien WHERE NguoiDungId = @id", new SqlParameter("@id", nd.NguoiDungId));
                if (d.Rows.Count > 0 && d.Rows[0]["BoMonId"] != DBNull.Value) bm = d.Rows[0]["BoMonId"];
            }
            var dt = DbHelper.Sql(sql,
                new SqlParameter("@k", nd.KhoaId.HasValue ? (object)nd.KhoaId.Value : DBNull.Value),
                new SqlParameter("@tbm", tbm ? 1 : 0), new SqlParameter("@bm", bm));
            var kq = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            foreach (DataRow r in dt.Rows) kq.Add((Convert.ToString(r[0]) ?? "").Trim());
            return kq;
        }
    }
}
