using System;
using System.Collections.Generic;
using System.Security.Cryptography;

namespace PlainPassword
{
    public static class Program
    {
        public static void Main(string[] args)
        {
            var repo = new UserRepository();
            var hasher = new PasswordHasher();

            var authService = new AuthService(repo, hasher);
            authService.Register("ivan", "password123");
            authService.Register("petr", "password123");
            //Console.WriteLine(authService.Login("ivan", "12345"));
            //Console.WriteLine(authService.Login("ivan", "querty"));

            repo.PrintUsers();
        }
    }
}