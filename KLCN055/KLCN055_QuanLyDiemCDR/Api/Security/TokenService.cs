using System;
using System.Configuration;
using System.Security.Cryptography;
using System.Text;
using Newtonsoft.Json.Linq;

namespace KLCN055_QuanLyDiemCDR.Api.Security
{
    public sealed class TokenInfo
    {
        public int NguoiDungId;
        public string VaiTro;
        public int? KhoaId;
        public DateTime HetHan;
    }

    /// <summary>Token Bearer tự ký: base64url(JSON) + "." + base64url(HMAC-SHA256). Khóa ở khóa cấu hình Api.Token.Khoa (appsettings.local.config).</summary>
    public static class TokenService
    {
        private static readonly DateTime Moc = new DateTime(1970, 1, 1, 0, 0, 0, DateTimeKind.Utc);

        private static byte[] Khoa()
        {
            var k = (ConfigurationManager.AppSettings["Api.Token.Khoa"] ?? "").Trim();
            if (k.Length < 32)
                throw new ConfigurationErrorsException("Thiếu khóa ký token: đặt Api.Token.Khoa (từ 32 ký tự) trong appsettings.local.config.");
            return Encoding.UTF8.GetBytes(k);
        }

        public static string Tao(int nguoiDungId, string vaiTro, int? khoaId, TimeSpan hanDung)
        {
            var het = (long)(DateTime.UtcNow.Add(hanDung) - Moc).TotalSeconds;
            var payload = new JObject
            {
                ["id"] = nguoiDungId,
                ["vt"] = vaiTro,
                ["kh"] = khoaId.HasValue ? (JToken)khoaId.Value : JValue.CreateNull(),
                ["exp"] = het
            }.ToString(Newtonsoft.Json.Formatting.None);
            var p = B64(Encoding.UTF8.GetBytes(payload));
            return p + "." + B64(Ky(p));
        }

        public static bool KiemTra(string token, out TokenInfo info)
        {
            info = null;
            try
            {
                if (string.IsNullOrEmpty(token)) return false;
                var phan = token.Split('.');
                if (phan.Length != 2 || phan[0].Length == 0 || phan[1].Length == 0) return false;

                // So sánh dạng chuỗi chuẩn (không giải mã) để chữ ký có bit đệm khác không bị chấp nhận.
                var kyDung = Encoding.ASCII.GetBytes(B64(Ky(phan[0])));
                var kyNhan = Encoding.ASCII.GetBytes(phan[1]);
                if (!BangNhauHangThoiGian(kyDung, kyNhan)) return false;

                var j = JObject.Parse(Encoding.UTF8.GetString(DeB64(phan[0])));
                var het = Moc.AddSeconds((long)j["exp"]);
                if (het <= DateTime.UtcNow) return false;

                info = new TokenInfo
                {
                    NguoiDungId = (int)j["id"],
                    VaiTro = (string)j["vt"],
                    KhoaId = j["kh"] == null || j["kh"].Type == JTokenType.Null ? (int?)null : (int)j["kh"],
                    HetHan = het
                };
                return true;
            }
            catch (ConfigurationErrorsException) { throw; }
            catch { return false; }
        }

        private static byte[] Ky(string phanDau)
        {
            using (var h = new HMACSHA256(Khoa())) return h.ComputeHash(Encoding.ASCII.GetBytes(phanDau));
        }

        private static bool BangNhauHangThoiGian(byte[] a, byte[] b)
        {
            if (a.Length != b.Length) return false;
            int d = 0;
            for (int i = 0; i < a.Length; i++) d |= a[i] ^ b[i];
            return d == 0;
        }

        private static string B64(byte[] d) { return Convert.ToBase64String(d).TrimEnd('=').Replace('+', '-').Replace('/', '_'); }

        private static byte[] DeB64(string s)
        {
            s = s.Replace('-', '+').Replace('_', '/');
            switch (s.Length % 4) { case 2: s += "=="; break; case 3: s += "="; break; }
            return Convert.FromBase64String(s);
        }
    }
}
