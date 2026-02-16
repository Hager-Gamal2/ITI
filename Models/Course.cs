using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITI.Models
{
    public  class Course
    {
        public int CourseId { get; set; }
        public string CourseName { get; set; }
        public int Duration { get; set; }
        public string Description { get; set; }

       
        public int Top_ID { get; set; }

        [InverseProperty(nameof(Topic.Courses))]
        public Topic CourseTopic { get; set; } = null!;

        [InverseProperty(nameof(Stud_Course.StuCourse))]
        public ICollection<Stud_Course> Stud_Courses { get; set; } = new HashSet<Stud_Course>();
        [InverseProperty(nameof(Course_Inst__.Course))]
        public ICollection<Course_Inst__> Course_Inst__s { get; set; } = new HashSet<Course_Inst__>();
    }
}
