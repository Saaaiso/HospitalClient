using HospitalClient.Data;
using System;
using System.Collections.Generic;
using System.Data;
using System.Text;

namespace HospitalClient.Repositories
{
    public class RaportRepository
    {
        public DataTable GetWardLoad() =>
                Db.GetTable("SELECT * FROM get_ward_load()");

        public DataTable GetPatients() =>
            Db.GetTable(@"SELECT p.last_name   AS ""Фамилия"",
                                 p.first_name  AS ""Имя"",
                                 p.father_name AS ""Отчество"",
                                 d.name        AS ""Диагноз"",
                                 w.name        AS ""Палата""
                          FROM people p
                          LEFT JOIN diagnosis d ON d.id = p.diagnosis_id
                          LEFT JOIN wards w     ON w.id = p.ward_id
                          ORDER BY p.last_name");
    }
}
