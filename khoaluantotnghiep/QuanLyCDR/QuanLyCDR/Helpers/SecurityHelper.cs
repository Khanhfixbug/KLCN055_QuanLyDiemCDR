using System.Security.Cryptography;
using System.Text;

namespace QuanLyCDR.Helpers
{
    public static class SecurityHelper
    {
        public static string Sha256(string input)
        {
            using (var sha = SHA256.Create())
            {
                var hash = sha.ComputeHash(Encoding.UTF8.GetBytes(input));
                var sb = new StringBuilder();
                foreach (var b in hash) sb.Append(b.ToString("x2"));
                return sb.ToString();
            }
        }
    }
}