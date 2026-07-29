using System;
using System.Collections.Generic;
using System.Security.Cryptography;

namespace PlainPassword
{
    public static class Program
    {
        public static void Main(string[] args)
        {
            var hasher = new PasswordHasher();

            var user = new User
            {
                Login = "ivan",
                PasswordHash = hasher.Hash("qwerty")
            };

            Console.WriteLine(CheckPassword(user, "qwer"));

            //var hash1 = hasher.Hash("password123");
            //var hash2 = hasher.Hash("password123");
            //var hash3 = hasher.Hash("password124");

            //Console.WriteLine(hash1);
            //Console.WriteLine(hash2);
            //Console.WriteLine(hash3);
        }

        public static bool CheckPassword(User user, string password)
        {
            var hasher = new PasswordHasher();
            return user.PasswordHash == hasher.Hash(password);
        }
    }
}