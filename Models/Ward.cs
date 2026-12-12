using System;
using System.Collections.Generic;
using System.Text;

namespace HospitalClient.Models
{
    public class Ward
    {
        public int Id { get; set; }
        public string Name { get; set; } = "";
        public int MaxCount { get; set; }
    }
}
