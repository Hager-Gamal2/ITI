using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITI.Models
{
    internal class Instructor
    {
        public int InstructorId { get; set; }
        public string InstructorName { get; set; }
        public Decimal Salary { get; set; }
        public string Address { get; set; }
        public Decimal HourRateBouns { get; set; }

    }
}
