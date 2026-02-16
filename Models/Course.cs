using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITI.Models
{
    internal class Course
    {
        public int CourseId { get; set; }
        public string CourseName { get; set; }
        public int Duration { get; set; }
        public string Description { get; set; }
        public int Top_ID { get; set; }

        [InverseProperty(nameof(Topic.Courses))]
        public Topic CourseTopic { get; set; } = null!;
    }
}
