using System;
using System.Collections.Generic;
using System.Text;
using HospitalClient.Data;
using HospitalClient.Models;
using Npgsql;

namespace HospitalClient.Services
{
    internal class AuthService
    {
        public static User? Login(string login, string password)
        {
            var table = Db.GetTable("SELECT password_hash, role FROM app_users WHERE login_hash = @l",
                new NpgsqlParameter("l", PasswordHasher.HashLogin(login)));

            if (table.Rows.Count == 0)
            {
                return null;
            }

            string hash = table.Rows[0]["password_hash"].ToString()!;

            if (!PasswordHasher.VerifyPassword(password, hash))
            {
                return null;
            }

            return new User
            {
                Login = login.Trim(),
                Role = table.Rows[0]["role"].ToString() ?? "user"
            };
        }
        public static void CreateUser(string login, string password, string role) =>
           Db.ExecuteNonQuery(
               "INSERT INTO app_users (login_hash, password_hash, role) VALUES (@l, @p, @r)",
               new NpgsqlParameter("l", PasswordHasher.HashLogin(login)),
               new NpgsqlParameter("p", PasswordHasher.HashPassword(password)),
               new NpgsqlParameter("r", role));

        public static void CreateUserIfMissing(string login, string password, string role)
        {
            string loginHash = PasswordHasher.HashLogin(login);
            var existing = Db.GetTable(
                "SELECT 1 FROM app_users WHERE login_hash = @l",
                new NpgsqlParameter("l", loginHash));

            if (existing.Rows.Count == 0)
                CreateUser(login, password, role);
        }

    }
    }       
