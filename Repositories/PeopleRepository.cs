using HospitalClient.Data;
using HospitalClient.Models;
using Npgsql;
using System;
using System.Collections.Generic;
using System.Data;
using System.Text;

namespace HospitalClient.Repositories
{
    public class PeopleRepository: IRepositories<People>
    {
        public DataTable GetAll() => Db.GetTable(
            @"SELECT p.id, p.first_name, p.last_name, p.father_name,
                     p.ward_id, w.name AS ward_name,
                     p.diagnosis_id, d.name AS diagnosis_name
              FROM people p
              LEFT JOIN wards w ON w.id = p.ward_id
              LEFT JOIN diagnosis d ON d.id = p.diagnosis_id
              ORDER BY p.last_name");

        public void Add(People person) =>
            Db.ExecuteNonQuery("INSERT INTO people (first_name, last_name, father_name, ward_id, diagnosis_id) VALUES (@first_name, @last_name, @father_name, @ward_id, @diagnosis_id)",
                new NpgsqlParameter("@first_name", person.FirstName),
                new NpgsqlParameter("@last_name", person.LastName),
                new NpgsqlParameter("@father_name", person.FatherName),
                new NpgsqlParameter("@ward_id", person.WardId),
                new NpgsqlParameter("@diagnosis_id", person.DiagnosisId));

        public void Update(People person) =>
            Db.ExecuteNonQuery("UPDATE people SET first_name = @first_name, last_name = @last_name, father_name = @father_name, ward_id = @ward_id, diagnosis_id = @diagnosis_id WHERE id = @id",
                new NpgsqlParameter("@first_name", person.FirstName),
                new NpgsqlParameter("@last_name", person.LastName),
                new NpgsqlParameter("@father_name", person.FatherName),
                new NpgsqlParameter("@ward_id", person.WardId),
                new NpgsqlParameter("@diagnosis_id", person.DiagnosisId),
                new NpgsqlParameter("@id", person.Id));

        public void Delete(int id) =>
            Db.ExecuteNonQuery("DELETE FROM people WHERE id = @id",
                new NpgsqlParameter("@id", id));

    }
}
