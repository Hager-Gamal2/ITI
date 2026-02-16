using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITI.Models
{



    public class Department
    {
        public int DeptId { get; set; }
        public string DeptName { get; set; }

        // One-to-Many Students
        [InverseProperty(nameof(Student.StuDepartment))]
        public ICollection<Student> Students { get; set; } = new List<Student>();

        // Head of Department (One-to-One)
        public int? Ins_ID { get; set; }
        [InverseProperty(nameof(Instructor.HeadOfDepartment))] // NEW PROPERTY
        public Instructor? Instructor { get; set; }

        // Teaching Instructors (One-to-Many)
        [InverseProperty(nameof(Instructor.TeachingDepartment))]
        public ICollection<Instructor> Instructors { get; set; } = new HashSet<Instructor>();
    }

}

