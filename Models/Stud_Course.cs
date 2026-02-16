using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITI.Models
{
    [PrimaryKey(nameof(Stud_Id), nameof(Course_Id))]

    public  class Stud_Course
    {
        public int Grade { get; set; }
        public int Stud_Id { get; set; }
        public int Course_Id { get; set; }
        public Student Student { get; set; } = null!;
        public Course StuCourse { get; set; } = null!;

    }
}
