using Npgsql;
using System;
using System.Collections.Generic;
using System.Data;
using System.Text;

namespace HospitalClient.Data
{
    internal class Db
    {
        private static readonly string connectionString = iniReader.GetConnectionString();

        public static NpgsqlConnection GetConnection()
        {
            var conn = new NpgsqlConnection(connectionString);
            conn.Open();
            return conn;
        }

        //Метод для SELECT и возвращения DataTable
        public static DataTable GetTable(string sql, params NpgsqlParameter[] parameters)
        {
            using var conn = GetConnection();
            using var cmd = new NpgsqlCommand(sql, conn);
            if (parameters != null)
            {
                cmd.Parameters.AddRange(parameters);
            }
            using var adapter = new NpgsqlDataAdapter(cmd);
            var table = new DataTable();
            adapter.Fill(table);
            return table;
        }

        //Метод для INSERT, UPDATE, DELETE и возвращения количества затронутых строк
        public static int ExecuteNonQuery(string sql, params NpgsqlParameter[] parameters)
        {
            using var conn = GetConnection();
            using var cmd = new NpgsqlCommand(sql, conn);
            if (parameters != null)
            {
                cmd.Parameters.AddRange(parameters);
            }
            return cmd.ExecuteNonQuery();
        }
    }
}
