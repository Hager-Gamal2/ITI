using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITI.Models
{
    public class Instructor
    {
        public int InstructorId { get; set; }
        public string InstructorName { get; set; }
        public Decimal Salary { get; set; }
        public string Address { get; set; }
        public Decimal HourRateBouns { get; set; }

        // Head of Department (One-to-One)
        [InverseProperty(nameof(Department.Instructor))]
        public Department? HeadOfDepartment { get; set; } // NEW property

        // Teaching Department (One-to-Many)
        public int Dept_ID { get; set; }
        [InverseProperty(nameof(Department.Instructors))]
        public Department TeachingDepartment { get; set; } = null!;
        [InverseProperty(nameof(Course_Inst__.Instructor))]
        public ICollection<Course_Inst__> Course_Inst__s { get; set; } = new HashSet<Course_Inst__>();
    }

}
