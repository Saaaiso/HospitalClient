using System;
using System.Collections.Generic;
using System.Text;

namespace HospitalClient.Models
{
    public class People
    {
        public int Id { get; set; }
        public string FirstName { get; set; } = "";
        public string LastName { get; set; } = "";
        public string FatherName { get; set; } = "";
        public int WardId { get; set; }
        public string WardName { get; set; } = "";
        public int DiagnosisId { get; set; }
        public string DiagnosisName { get; set; } = "";

    }
}
