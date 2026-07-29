using System.Security.Cryptography;
using System.Text;

namespace PlainPassword
{
    public class PasswordHasher
    {
        public string Hash(string password)
        {
            byte[] bytes = Encoding.UTF8.GetBytes(password);

            byte[] hash = SHA256.HashData(bytes);

            return Convert.ToHexString(hash);
        }

        public bool Verify(string password, string hash)
        {
            //правильный алгоритм для PBKDF2 (сейчас SHA256)
            //1. из сохранённого хэша будет извлечена соль;
            //2. пароль будет захэширован с этой солью;
            //3. результаты будут сравнены безопасным способом.

            //но сейчас(SHA256) алгоритм простой - сравнение
            return Hash(password) == hash;
        }
    }
}
