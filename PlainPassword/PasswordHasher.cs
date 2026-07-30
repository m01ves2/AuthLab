using System.Security.Cryptography;
using System.Text;

namespace PlainPassword
{
    public class PasswordHasher
    {
        private const int SaltSize = 16;
        private const int HashSize = 32;
        private const int Iterations = 100_000;

        public string Hash(string password, string salt)
        {
            byte[] passwordBytes = Encoding.UTF8.GetBytes(password);
            byte[] saltBytes = Encoding.UTF8.GetBytes(salt);

            byte[] hash = Rfc2898DeriveBytes.Pbkdf2(passwordBytes, saltBytes, Iterations, HashAlgorithmName.SHA256, HashSize);

            return Convert.ToHexString(hash);
        }

        public bool Verify(string password, string salt, string hash)
        {
            //правильный алгоритм для PBKDF2 (сейчас SHA256)
            //1. из сохранённого хэша будет извлечена соль;
            //2. пароль будет захэширован с этой солью;
            //3. результаты будут сравнены безопасным способом.

            //но сейчас(SHA256) алгоритм простой - сравнение
            return Hash(password, salt) == hash;
        }

        public string GenerateSalt()
        {
            byte[] salt = RandomNumberGenerator.GetBytes(SaltSize);
            return Convert.ToHexString(salt);
        }
    }
}
