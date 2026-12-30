using System;
using System.Runtime.InteropServices;
using System.Security.Cryptography;
using System.Text;

namespace KLCN055_QuanLyDiemCDR.Helpers
{
    /// <summary>
    /// Băm mật khẩu PBKDF2 (RFC 2898) với salt ngẫu nhiên.
    /// Định dạng lưu:  PBKDF2$sốLầnLặp$saltBase64$hashBase64
    /// Tương thích ngược hash SHA256 cũ (hex 64 ký tự): Verify nhận cả hai dạng,
    /// còn IsLegacy() cho phép nâng cấp trong suốt khi người dùng đăng nhập.
    /// </summary>
    public static class PasswordHasher
    {
        private const int SaltSize = 16;        // salt 128-bit
        private const int KeySize = 32;         // key 256-bit
        private const int Iterations = 100000;  // PBKDF2-HMAC-SHA1 (giống Rfc2898DeriveBytes mặc định)
        private const string Prefix = "PBKDF2$";

        /// <summary>Tạo hash mới (PBKDF2 + salt ngẫu nhiên).</summary>
        public static string Hash(string password)
        {
            if (password == null) throw new ArgumentNullException("password");

            var salt = new byte[SaltSize];
            using (var rng = new RNGCryptoServiceProvider())
            {
                rng.GetBytes(salt);
            }

            var key = Derive(password, salt, Iterations, KeySize);
            return Prefix + Iterations + "$"
                 + Convert.ToBase64String(salt) + "$"
                 + Convert.ToBase64String(key);
        }

        /// <summary>Kiểm tra mật khẩu nhập vào với hash đang lưu (cả PBKDF2 lẫn SHA256 cũ).</summary>
        public static bool Verify(string password, string storedHash)
        {
            if (string.IsNullOrEmpty(password) || string.IsNullOrEmpty(storedHash))
                return false;

            // ---- Dạng mới: PBKDF2$iter$salt$key ----
            if (storedHash.StartsWith(Prefix, StringComparison.Ordinal))
            {
                var parts = storedHash.Substring(Prefix.Length).Split('$');
                if (parts.Length != 3) return false;

                int iterations;
                if (!int.TryParse(parts[0], out iterations) || iterations <= 0) return false;

                byte[] salt, key;
                try
                {
                    salt = Convert.FromBase64String(parts[1]);
                    key = Convert.FromBase64String(parts[2]);
                }
                catch (FormatException) { return false; }

                return SlowEquals(Derive(password, salt, iterations, key.Length), key);
            }

            // ---- Dạng cũ: SHA256 hex không salt ----
            return string.Equals(storedHash, Sha256Hex(password), StringComparison.OrdinalIgnoreCase);
        }

        /// <summary>True nếu hash đang lưu vẫn là SHA256 cũ → cần nâng cấp khi đăng nhập.</summary>
        public static bool IsLegacy(string storedHash)
        {
            return string.IsNullOrEmpty(storedHash)
                || !storedHash.StartsWith(Prefix, StringComparison.Ordinal);
        }

        // SHA256 hex kiểu cũ — CHỈ giữ để Verify các hash cũ, không dùng để tạo mới
        private static string Sha256Hex(string input)
        {
            using (var sha = SHA256.Create())
            {
                var bytes = sha.ComputeHash(Encoding.UTF8.GetBytes(input));
                var sb = new StringBuilder(bytes.Length * 2);
                foreach (var b in bytes) sb.Append(b.ToString("x2"));
                return sb.ToString();
            }
        }

        // PBKDF2-HMAC-SHA1, cùng kết quả với Rfc2898DeriveBytes. Rfc2898DeriveBytes của .NET Framework viết bằng mã quản lý,
        // 100.000 vòng mất 0,5-1,5 giây mỗi lần đăng nhập; bản CNG của Windows (bcrypt.dll) chỉ mất vài chục mili giây.
        private static byte[] Derive(string password, byte[] salt, int iterations, int length)
        {
            try { return DeriveCng(password, salt, iterations, length); }
            catch (Exception ex) when (ex is DllNotFoundException || ex is EntryPointNotFoundException || ex is CryptographicException)
            {
                using (var pb = new Rfc2898DeriveBytes(password, salt, iterations))
                    return pb.GetBytes(length);
            }
        }

        private static byte[] DeriveCng(string password, byte[] salt, int iterations, int length)
        {
            IntPtr alg;
            int st = BCryptOpenAlgorithmProvider(out alg, "SHA1", null, BCRYPT_ALG_HANDLE_HMAC_FLAG);
            if (st != 0) throw new CryptographicException(st);
            try
            {
                var pw = new UTF8Encoding(false).GetBytes(password);   // Rfc2898DeriveBytes(string, ...) cũng mã hóa UTF-8
                var key = new byte[length];
                st = BCryptDeriveKeyPBKDF2(alg, pw, pw.Length, salt, salt.Length, (ulong)iterations, key, key.Length, 0);
                if (st != 0) throw new CryptographicException(st);
                return key;
            }
            finally { BCryptCloseAlgorithmProvider(alg, 0); }
        }

        private const int BCRYPT_ALG_HANDLE_HMAC_FLAG = 0x8;

        [DllImport("bcrypt.dll", CharSet = CharSet.Unicode)]
        private static extern int BCryptOpenAlgorithmProvider(out IntPtr phAlgorithm, string pszAlgId, string pszImplementation, int dwFlags);

        [DllImport("bcrypt.dll")]
        private static extern int BCryptCloseAlgorithmProvider(IntPtr hAlgorithm, int dwFlags);

        [DllImport("bcrypt.dll")]
        private static extern int BCryptDeriveKeyPBKDF2(IntPtr hPrf, byte[] pbPassword, int cbPassword, byte[] pbSalt, int cbSalt,
                                                        ulong cIterations, byte[] pbDerivedKey, int cbDerivedKey, int dwFlags);

        // So sánh thời gian không đổi (chống timing attack)
        private static bool SlowEquals(byte[] a, byte[] b)
        {
            if (a == null || b == null) return false;
            int diff = a.Length ^ b.Length;
            for (int i = 0; i < a.Length && i < b.Length; i++)
                diff |= a[i] ^ b[i];
            return diff == 0;
        }
    }
}