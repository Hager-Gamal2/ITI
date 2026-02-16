using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITI.Models
{
    public class Topic
    {
        public int TopicId { get; set; }
        public string TopicName { get; set; }
        [InverseProperty(nameof(Course.CourseTopic))]
        public ICollection<Course> Courses { get; set; } = new HashSet<Course>();
    }
}
