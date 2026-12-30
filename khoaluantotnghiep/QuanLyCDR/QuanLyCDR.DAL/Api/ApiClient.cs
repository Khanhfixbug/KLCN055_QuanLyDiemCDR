using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;
using System.Threading.Tasks;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

namespace QuanLyCDR.Data
{
    /// <summary>Lỗi khi gọi API. Ma = 0 nghĩa là không gọi được máy chủ; HetPhien = true khi token hết hạn/không còn hiệu lực (cần đăng nhập lại).</summary>
    public class ApiException : Exception
    {
        public HttpStatusCode Ma { get; private set; }
        public bool HetPhien { get; private set; }
        public ApiException(HttpStatusCode ma, string thongDiep, bool hetPhien = false) : base(thongDiep)
        {
            Ma = ma; HetPhien = hetPhien;
        }
    }

    public class PhienDangNhap
    {
        public int NguoiDungId { get; set; }
        public string TaiKhoan { get; set; }
        public string HoTen { get; set; }
        public string VaiTro { get; set; }
        public int? KhoaId { get; set; }
        public bool BatBuocDoiMatKhau { get; set; }
    }

    /// <summary>
    /// Máy khách gọi API của web thay cho nối thẳng SQL. Địa chỉ gốc ở App.config (Api.BaseUrl). Token Bearer chỉ giữ trong bộ nhớ.
    /// Danh sách (mảng JSON) được đổi thành DataTable: kiểu cột suy ra từ giá trị đầu tiên khác null của cột
    /// (số nguyên -> int, hoặc long nếu vượt int; số thực -> decimal; true/false -> bool; ngày -> DateTime; còn lại -> string).
    /// </summary>
    public static class ApiClient
    {
        private static HttpClient _http;
        private static string _token;

        public static bool DaDangNhap { get { return !string.IsNullOrEmpty(_token); } }

        public static void Khoi(string baseUrl)
        {
            if (string.IsNullOrWhiteSpace(baseUrl)) throw new ConfigurationErrorsException("Thiếu Api.BaseUrl trong App.config.");
            if (!baseUrl.EndsWith("/")) baseUrl += "/";
            _http = new HttpClient { BaseAddress = new Uri(baseUrl), Timeout = TimeSpan.FromMinutes(10) };
        }

        public static void DangXuat()
        {
            _token = null;
            if (_http != null) _http.DefaultRequestHeaders.Authorization = null;
        }

        public static PhienDangNhap DangNhap(string taiKhoan, string matKhau, string maKhoa)
        {
            var j = Gui<JObject>(HttpMethod.Post, "api/auth/dangnhap", new { taiKhoan, matKhau, maKhoa });
            _token = (string)j["token"];
            _http.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", _token);
            return new PhienDangNhap
            {
                NguoiDungId = (int)j["nguoiDungId"],
                TaiKhoan = (string)j["taiKhoan"],
                HoTen = (string)j["hoTen"],
                VaiTro = ((string)j["vaiTro"] ?? "").Trim(),
                KhoaId = j["khoaId"] == null || j["khoaId"].Type == JTokenType.Null ? (int?)null : (int)j["khoaId"],
                BatBuocDoiMatKhau = j["batBuocDoiMatKhau"] != null && j["batBuocDoiMatKhau"].Type == JTokenType.Boolean && (bool)j["batBuocDoiMatKhau"]
            };
        }

        public static DataTable LayBang(string duongDan) { return GuiBang(HttpMethod.Get, duongDan, null); }

        /// <summary>Chuỗi truy vấn "?a=1&b=x" từ các thuộc tính của đối tượng (bỏ thuộc tính null; số dùng văn hóa bất biến).</summary>
        public static string Q(object tham)
        {
            if (tham == null) return "";
            var ds = new List<string>();
            foreach (var p in tham.GetType().GetProperties())
            {
                var v = p.GetValue(tham, null);
                if (v == null || v is DBNull) continue;
                string s = v is bool ? ((bool)v ? "true" : "false")
                         : v is IFormattable ? ((IFormattable)v).ToString(null, System.Globalization.CultureInfo.InvariantCulture)
                         : v.ToString();
                ds.Add(Uri.EscapeDataString(p.Name) + "=" + Uri.EscapeDataString(s));
            }
            return ds.Count == 0 ? "" : "?" + string.Join("&", ds);
        }

        /// <summary>Gọi API không cần kết quả (thay cho ExecNonQuery*).</summary>
        public static void GuiVoid(HttpMethod phuongThuc, string duongDan, object noiDung)
        {
            GuiChuoi(phuongThuc, duongDan, noiDung);
        }

        /// <summary>Gọi API trả một giá trị đơn {"value": ...} (thay cho ExecScalar*); null nếu không có.</summary>
        public static object LayGiaTri(HttpMethod phuongThuc, string duongDan, object noiDung)
        {
            var s = GuiChuoi(phuongThuc, duongDan, noiDung);
            if (string.IsNullOrWhiteSpace(s)) return null;
            var v = JObject.Parse(s)["value"] as JValue;
            return v == null || v.Type == JTokenType.Null ? null : v.Value;
        }

        public static T Lay<T>(string duongDan) { return Gui<T>(HttpMethod.Get, duongDan, null); }

        public static T Gui<T>(HttpMethod phuongThuc, string duongDan, object noiDung)
        {
            var s = GuiChuoi(phuongThuc, duongDan, noiDung);
            if (string.IsNullOrWhiteSpace(s)) return default(T);
            return JsonConvert.DeserializeObject<T>(s);
        }

        /// <summary>Gọi API trả nhiều bảng (mảng các mảng JSON) thành DataSet (thay cho SqlDataAdapter.Fill(DataSet)).</summary>
        public static DataSet GuiDataSet(HttpMethod phuongThuc, string duongDan, object noiDung)
        {
            var ds = new DataSet();
            var s = GuiChuoi(phuongThuc, duongDan, noiDung);
            if (string.IsNullOrWhiteSpace(s)) return ds;
            foreach (var bang in JArray.Parse(s))
            {
                var t = ToTable((JArray)bang);
                t.TableName = "Table" + ds.Tables.Count;
                ds.Tables.Add(t);
            }
            return ds;
        }

        public static DataTable GuiBang(HttpMethod phuongThuc, string duongDan, object noiDung)
        {
            var kq = GuiChuoiCot(phuongThuc, duongDan, noiDung);
            if (string.IsNullOrWhiteSpace(kq.Item1)) return new DataTable();
            var t = JToken.Parse(kq.Item1);
            return ToTable(t as JArray ?? new JArray(t), kq.Item2);
        }

        private static string GuiChuoi(HttpMethod phuongThuc, string duongDan, object noiDung)
        {
            return GuiChuoiCot(phuongThuc, duongDan, noiDung).Item1;
        }

        /// <summary>Trả (thân phản hồi, giá trị header X-Bang-Cot mô tả cột nếu server trả DataTable).</summary>
        private static Tuple<string, string> GuiChuoiCot(HttpMethod phuongThuc, string duongDan, object noiDung)
        {
            if (_http == null) Khoi(ConfigurationManager.AppSettings["Api.BaseUrl"]);
            // GET không có thân: tham số đi theo chuỗi truy vấn.
            if (phuongThuc == HttpMethod.Get && noiDung != null) { duongDan += (duongDan.Contains("?") ? "&" + Q(noiDung).TrimStart('?') : Q(noiDung)); noiDung = null; }
            // Chạy ngoài luồng giao diện để HttpClient không bị khóa chéo với vòng lặp thông điệp của WinForms.
            return Task.Run(() => GuiAsync(phuongThuc, duongDan, noiDung)).GetAwaiter().GetResult();
        }

        private static async Task<Tuple<string, string>> GuiAsync(HttpMethod phuongThuc, string duongDan, object noiDung)
        {
            var req = new HttpRequestMessage(phuongThuc, duongDan.TrimStart('/'));
            if (noiDung != null)
                req.Content = new StringContent(JsonConvert.SerializeObject(noiDung), Encoding.UTF8, "application/json");

            HttpResponseMessage resp;
            string body;
            try
            {
                resp = await _http.SendAsync(req).ConfigureAwait(false);
                body = await resp.Content.ReadAsStringAsync().ConfigureAwait(false);
            }
            catch (Exception ex) when (ex is HttpRequestException || ex is TaskCanceledException || ex is WebException)
            {
                var goc = ex.InnerException != null ? ex.InnerException.Message : ex.Message;
                throw new ApiException(0,
                    "Không kết nối được máy chủ API (" + _http.BaseAddress + ").\n" +
                    "Hãy chạy website (F5 trong Visual Studio) trước, kiểm tra khóa Api.BaseUrl trong App.config; " +
                    "nếu dùng https mà báo lỗi chứng chỉ thì đổi sang địa chỉ http của IIS Express.\n\nChi tiết: " + goc);
            }

            if (resp.IsSuccessStatusCode)
            {
                IEnumerable<string> cot;
                return Tuple.Create(body, resp.Headers.TryGetValues("X-Bang-Cot", out cot) ? string.Join("", cot) : null);
            }

            string tb = null;
            try { tb = (string)JObject.Parse(body)["message"]; } catch { }
            bool hetPhien = resp.StatusCode == HttpStatusCode.Unauthorized && DaDangNhap;
            if (hetPhien) DangXuat();
            throw new ApiException(resp.StatusCode, tb ?? ("Lỗi máy chủ (" + (int)resp.StatusCode + ")."), hetPhien);
        }

        /// <summary>cot = "Ten:ma|Ten:ma" (ten mã hóa URL; ma i=int l=long d=decimal b=bool t=DateTime s=string) do server gửi; dùng để bảng rỗng vẫn đủ cột và kiểu cột đúng theo SQL.</summary>
        internal static DataTable ToTable(JArray hang, string cot = null)
        {
            var dt = new DataTable();
            if (!string.IsNullOrEmpty(cot))
                foreach (var phan in cot.Split('|'))
                {
                    var kv = phan.Split(':');
                    if (kv.Length != 2) continue;
                    var tenCot = Uri.UnescapeDataString(kv[0]);
                    if (dt.Columns.Contains(tenCot)) continue;
                    Type kieu = kv[1] == "i" ? typeof(int) : kv[1] == "l" ? typeof(long) : kv[1] == "d" ? typeof(decimal)
                              : kv[1] == "b" ? typeof(bool) : kv[1] == "t" ? typeof(DateTime) : typeof(string);
                    dt.Columns.Add(tenCot, kieu);
                }
            var ten = new List<string>();
            foreach (JObject o in hang.OfType<JObject>())
                foreach (var p in o.Properties())
                    if (!ten.Contains(p.Name)) ten.Add(p.Name);

            foreach (var c in ten)
            {
                if (dt.Columns.Contains(c)) continue;
                Type kieu = typeof(string);
                bool nguyen = false, thuc = false;
                long lon = 0;
                foreach (JObject o in hang.OfType<JObject>())
                {
                    JToken v;
                    if (!o.TryGetValue(c, out v) || v.Type == JTokenType.Null) continue;
                    switch (v.Type)
                    {
                        case JTokenType.Integer: nguyen = true; lon = Math.Max(lon, Math.Abs((long)v)); break;
                        case JTokenType.Float: thuc = true; break;
                        case JTokenType.Boolean: kieu = typeof(bool); break;
                        case JTokenType.Date: kieu = typeof(DateTime); break;
                    }
                    if (kieu != typeof(string) && !nguyen && !thuc) break;
                }
                if (thuc) kieu = typeof(decimal);
                else if (nguyen) kieu = lon > int.MaxValue ? typeof(long) : typeof(int);
                dt.Columns.Add(c, kieu);
            }

            foreach (JObject o in hang.OfType<JObject>())
            {
                var r = dt.NewRow();
                foreach (var p in o.Properties())
                {
                    if (p.Value.Type == JTokenType.Null) { r[p.Name] = DBNull.Value; continue; }
                    var kieu = dt.Columns[p.Name].DataType;
                    r[p.Name] = kieu == typeof(string)
                        ? (p.Value.Type == JTokenType.String ? (string)p.Value : p.Value.ToString(Formatting.None))
                        : p.Value.ToObject(kieu);
                }
                dt.Rows.Add(r);
            }
            return dt;
        }
    }
}
