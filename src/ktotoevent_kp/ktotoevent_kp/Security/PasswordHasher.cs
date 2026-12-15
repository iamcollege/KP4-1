using System.Security.Cryptography;
using System.Text;

namespace ktotoevent_kp.Security
{
    public static class PasswordHasher
    {
        public static string Sha256(string password)
        {
            using (var sha256 = SHA256.Create())
            {
                var bytes = sha256.ComputeHash(Encoding.UTF8.GetBytes(password ?? string.Empty));
                var builder = new StringBuilder(bytes.Length * 2);
                foreach (var value in bytes)
                    builder.Append(value.ToString("x2"));
                return builder.ToString();
            }
        }
    }
}
