using System;
using System.Security.Cryptography;
using System.Text;

namespace Portfolio.Helpers
{
    public static class PasswordHasher
    {
        private const int WorkFactor = 12;

        /// <summary>Returns a BCrypt hash of <paramref name="password"/>.</summary>
        public static string Hash(string password)
            => BCrypt.Net.BCrypt.HashPassword(password ?? string.Empty, WorkFactor);

        /// <summary>
        /// Verifies a plain-text password against a stored hash.
        /// Supports BCrypt as well as backward-compatible fallback for legacy SHA-256 hashes.
        /// </summary>
        public static bool Verify(string password, string storedHash)
        {
            if (string.IsNullOrWhiteSpace(storedHash)) return false;

            // BCrypt hashes start with "$2a$", "$2b$", or "$2y$"
            if (IsBCrypt(storedHash))
            {
                try
                {
                    return BCrypt.Net.BCrypt.Verify(password ?? string.Empty, storedHash);
                }
                catch
                {
                    return false;
                }
            }

            // Fallback for legacy SHA-256 hash (uppercase hex 64 chars)
            return string.Equals(HashLegacySha256(password), storedHash, StringComparison.OrdinalIgnoreCase);
        }

        public static bool IsBCrypt(string hash)
            => !string.IsNullOrEmpty(hash) && hash.StartsWith("$2");

        private static string HashLegacySha256(string password)
        {
            using (var sha = SHA256.Create())
            {
                var bytes = sha.ComputeHash(Encoding.UTF8.GetBytes(password ?? string.Empty));
                var sb = new StringBuilder(64);
                foreach (var b in bytes) sb.Append(b.ToString("X2"));
                return sb.ToString();
            }
        }
    }
}