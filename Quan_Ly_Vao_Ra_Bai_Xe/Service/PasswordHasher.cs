using System.Security.Cryptography;
using System.Text;

namespace Quan_Ly_Vao_Ra_Bai_Xe.Service
{
    public static class PasswordHasher
    {
        public static (byte[] salt, byte[] hash) Hash(string password, int iter = 100_000)
        {
            var salt = RandomNumberGenerator.GetBytes(16);
            using var pbk = new Rfc2898DeriveBytes(password ?? "", salt, iter, HashAlgorithmName.SHA256);
            var hash = pbk.GetBytes(32);
            return (salt, hash);
        }

        public static bool Verify(string password, byte[] salt, byte[] expectedHash, int iter = 100_000)
        {
            if (salt == null || expectedHash == null) return false;
            using var pbk = new Rfc2898DeriveBytes(password ?? "", salt, iter, HashAlgorithmName.SHA256);
            var hash = pbk.GetBytes(expectedHash.Length);
            return SlowEquals(hash, expectedHash);
        }

        private static bool SlowEquals(byte[] a, byte[] b)
        {
            if (a == null || b == null || a.Length != b.Length) return false;
            int diff = 0; for (int i = 0; i < a.Length; i++) diff |= a[i] ^ b[i];
            return diff == 0;
        }

        public static byte[] Sha256(string input)
        {
            using var sha = SHA256.Create();
            return sha.ComputeHash(Encoding.UTF8.GetBytes(input ?? ""));
        }
    }
}
