using System;
using System.Linq;
using System.Security.Cryptography;

namespace ChurchMS1.Security
{
    /// <summary>
    /// PBKDF2 password hashing helper.
    /// Stored format: PBKDF2$<iterations>$<saltBase64>$<hashBase64>
    /// </summary>
    public static class PasswordHasher
    {
        private const int SaltSize = 16;     // 128-bit
        private const int KeySize = 32;      // 256-bit
        private const int Iterations = 100_000;

        public static string Hash(string password)
        {
            if (password == null) throw new ArgumentNullException(nameof(password));

            byte[] salt = RandomNumberGenerator.GetBytes(SaltSize);
            byte[] key = Rfc2898DeriveBytes.Pbkdf2(
                password,
                salt,
                Iterations,
                HashAlgorithmName.SHA256,
                KeySize);

            return $"PBKDF2${Iterations}${Convert.ToBase64String(salt)}${Convert.ToBase64String(key)}";
        }

        public static bool Verify(string password, string storedHash)
        {
            if (string.IsNullOrWhiteSpace(password) || string.IsNullOrWhiteSpace(storedHash)) return false;

            // Backward-compat support (if older DB stored plain text).
            // You can remove this once all accounts are migrated.
            if (!storedHash.StartsWith("PBKDF2$", StringComparison.Ordinal))
            {
                var a = System.Text.Encoding.UTF8.GetBytes(password);
                var b = System.Text.Encoding.UTF8.GetBytes(storedHash);
                if (a.Length != b.Length) return false;
                return CryptographicOperations.FixedTimeEquals(a, b);
            }

            var parts = storedHash.Split('$');
            if (parts.Length != 4) return false;

            if (!int.TryParse(parts[1], out int iterations)) return false;

            byte[] salt = Convert.FromBase64String(parts[2]);
            byte[] expected = Convert.FromBase64String(parts[3]);

            byte[] actual = Rfc2898DeriveBytes.Pbkdf2(
                password,
                salt,
                iterations,
                HashAlgorithmName.SHA256,
                expected.Length);

            return CryptographicOperations.FixedTimeEquals(actual, expected);
        }

        public static string GenerateStrongPassword(int length = 14)
        {
            if (length < 12) length = 12;

            const string lower = "abcdefghijklmnopqrstuvwxyz";
            const string upper = "ABCDEFGHIJKLMNOPQRSTUVWXYZ";
            const string digits = "0123456789";
            const string special = "!@#$%^&*()-_=+[]{};:,.?";

            // Ensure at least 1 from each category
            char[] pwd = new char[length];
            pwd[0] = Pick(upper);
            pwd[1] = Pick(lower);
            pwd[2] = Pick(digits);
            pwd[3] = Pick(special);

            string all = lower + upper + digits + special;
            for (int i = 4; i < length; i++)
                pwd[i] = Pick(all);

            // Shuffle
            for (int i = pwd.Length - 1; i > 0; i--)
            {
                int j = RandomNumberGenerator.GetInt32(i + 1);
                (pwd[i], pwd[j]) = (pwd[j], pwd[i]);
            }

            return new string(pwd);
        }

        private static char Pick(string chars)
        {
            int i = RandomNumberGenerator.GetInt32(chars.Length);
            return chars[i];
        }
    }
}
