using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITI.Models
{
    [PrimaryKey(nameof(Inst_ID), nameof(Course_ID))]
    public class Course_Inst__
    {
        public int Evaluate     { get; set; }
        public int Inst_ID { get; set; }
        public int Course_ID  { get; set; }
        public Instructor Instructor { get; set; } = null!;
        public Course Course { get; set; } = null!;
    }
}
