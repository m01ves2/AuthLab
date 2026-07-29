using System;
using System.Security.Cryptography;

namespace PlainPassword
{
    public static class Program
    {
        public static void Main(string[] args)
        {
            var repository = new UserRepository();
            var authService = new AuthService(repository);

            SHA256 mySHA256 = SHA256.Create();
            byte[] hashValue = mySHA256.ComputeHash(new Str());
            Console.WriteLine(hash.Length);

            authService.Register("ivan", "12345");
            Console.WriteLine(authService.Login("ivan", "12345"));
            Console.WriteLine(authService.Login("ivan", "wrong"));
        }
    }
}