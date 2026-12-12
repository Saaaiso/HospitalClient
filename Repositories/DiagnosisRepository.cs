using HospitalClient.Data;
using HospitalClient.Models;
using Npgsql;
using System;
using System.Collections.Generic;
using System.Data;
using System.Text;

namespace HospitalClient.Repositories
{
    public class DiagnosisRepository : IRepositories<Diagnosis>
    {
        public DataTable GetAll() => Db.GetTable("SELECT id, name FROM diagnosis ORDER BY name");

        public void Add(Diagnosis diagnosis) =>
            Db.ExecuteNonQuery("INSERT INTO diagnosis (name) VALUES (@name)",
                new NpgsqlParameter("@name", diagnosis.Name));

        public void Update(Diagnosis diagnosis) =>
            Db.ExecuteNonQuery("UPDATE diagnosis SET name = @name WHERE id = @id",
                new NpgsqlParameter("@name", diagnosis.Name),
                new NpgsqlParameter("@id", diagnosis.Id));

        public void Delete(int id) =>
            Db.ExecuteNonQuery("DELETE FROM diagnosis WHERE id = @id",
                new NpgsqlParameter("@id", id));

    }
}
