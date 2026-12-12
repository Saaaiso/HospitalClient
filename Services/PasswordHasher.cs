using System;
using System.Collections.Generic;
using System.Text;
using System.Security.Cryptography;

namespace HospitalClient.Services
{
    public class PasswordHasher
    {
        public static string HashLogin(string login)
        {
            byte[] bytes = SHA256.HashData(Encoding.UTF8.GetBytes(login.Trim().ToLowerInvariant()));
            return Convert.ToHexString(bytes);
        }

        public static string HashPassword(string password)
        {
            return BCrypt.Net.BCrypt.HashPassword(password);
        }

        public static bool VerifyPassword(string password, string hashedPassword)
        {
            return BCrypt.Net.BCrypt.Verify(password, hashedPassword);
        }
    }
}
