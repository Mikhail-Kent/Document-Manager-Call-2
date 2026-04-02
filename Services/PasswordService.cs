using System.Security.Cryptography;
using System.Text;

namespace DocumentManagerApi.Services
{
    public class PasswordService
    {
        public string HashPassword(string password)
        {
            var salt = RandomNumberGenerator.GetBytes(16);
            var hash = SHA256.HashData(Combine(salt, Encoding.UTF8.GetBytes(password)));

            return $"{Convert.ToBase64String(salt)}.{Convert.ToBase64String(hash)}";
        }

        public bool VerifyPassword(string password, string storedHash)
        {
            var parts = storedHash.Split('.');
            if (parts.Length != 2)
            {
                return false;
            }

            var salt = Convert.FromBase64String(parts[0]);
            var expectedHash = Convert.FromBase64String(parts[1]);
            var actualHash = SHA256.HashData(Combine(salt, Encoding.UTF8.GetBytes(password)));

            return CryptographicOperations.FixedTimeEquals(expectedHash, actualHash);
        }

        private static byte[] Combine(byte[] first, byte[] second)
        {
            var result = new byte[first.Length + second.Length];
            Buffer.BlockCopy(first, 0, result, 0, first.Length);
            Buffer.BlockCopy(second, 0, result, first.Length, second.Length);
            return result;
        }
    }
}
