using System;
using System.Collections.Generic;
using System.Text;
using IniParser;
using IniParser.Model;
using Npgsql;


namespace HospitalClient.Data
{
    internal class iniReader
    {
        public static string GetConnectionString()
        {
            string filePath = Path.Combine(AppContext.BaseDirectory, "Config", "db.ini");

            if (!File.Exists(filePath))
                throw new FileNotFoundException("Файл параметров подключения не найден.", filePath);

            var parser = new FileIniDataParser();
            IniData data = parser.ReadFile(filePath);
            KeyDataCollection db = data["Database"];

            var builder = new NpgsqlConnectionStringBuilder
            {
                Host = GetSetting("HOSPITAL_DB_HOST", db["Host"]),
                Port = int.Parse(GetSetting("HOSPITAL_DB_PORT", db["Port"])),
                Database = GetSetting("HOSPITAL_DB_NAME", db["Database"]),
                Username = GetSetting("HOSPITAL_DB_USER", db["Username"]),
                Password = GetSetting("HOSPITAL_DB_PASSWORD", db["Password"]),
                SearchPath = GetSetting("HOSPITAL_DB_SEARCH_PATH", db["SearchPath"])
            };

            return builder.ConnectionString;
        }

        private static string GetSetting(string environmentVariable, string fallback)
        {
            string? value = Environment.GetEnvironmentVariable(environmentVariable);
            return string.IsNullOrWhiteSpace(value) ? fallback : value;
        }
    }
}
