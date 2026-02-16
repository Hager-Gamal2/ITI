using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITI.Models
{
    internal class Student
    {
        public int StdId { get; set; }
        public string FName { get; set; }
        public string LName { get; set; }
        public string Address { get; set; }
        public int Age { get; set; }
        public int Dep_Id { get; set; }

        [InverseProperty(nameof(Department.Students))]
        public Department StuDepartment { get; set; } = null!;
    }

}
