using System;
using System.Collections.Generic;
using System.Text;
using Npgsql;
using System.Data;
using HospitalClient.Data;
using HospitalClient.Models;


namespace HospitalClient.Repositories
{
    public class WardRepository : IRepositories<Ward>
    {
        public DataTable GetAll() => Db.GetTable(
            @"SELECT w.id, w.name, w.max_count, COUNT(p.id) AS occupied_count
              FROM wards w
              LEFT JOIN people p ON p.ward_id = w.id
              GROUP BY w.id, w.name, w.max_count
              ORDER BY w.name");

        public DataTable GetAvailableWards(int personId) => Db.GetTable(
            @"SELECT w.id, w.name, w.max_count, COUNT(p.id) AS occupied_count
              FROM wards w
              LEFT JOIN people p ON p.ward_id = w.id AND p.id <> @person_id
              GROUP BY w.id, w.name, w.max_count
              HAVING COUNT(p.id) < w.max_count
              ORDER BY w.name",
            new NpgsqlParameter("@person_id", personId));

        public void Add(Ward ward) => 
            Db.ExecuteNonQuery("INSERT INTO wards (name, max_count) VALUES (@name, @max_count)",
                new NpgsqlParameter("@name", ward.Name),
                new NpgsqlParameter("@max_count", ward.MaxCount));                 
        
        public void Update(Ward ward) => 
            Db.ExecuteNonQuery("UPDATE wards SET name = @name, max_count = @max_count WHERE id = @id",
                new NpgsqlParameter("@name", ward.Name),
                new NpgsqlParameter("@max_count", ward.MaxCount),
                new NpgsqlParameter("@id", ward.Id));

        public void Delete(int id) => 
            Db.ExecuteNonQuery("DELETE FROM wards WHERE id = @id",
                new NpgsqlParameter("@id", id));


    }
}
