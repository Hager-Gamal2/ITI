using ITI.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITI.Configurations
{
    internal class Stud_CourseConfig : IEntityTypeConfiguration<Stud_Course>
    {
        public void Configure(Microsoft.EntityFrameworkCore.Metadata.Builders.EntityTypeBuilder<Stud_Course> builder)
        {
                builder.HasKey(SC=>new {SC.Stud_Id,SC.Course_Id});
            builder.Property(SC=>SC.Grade).IsRequired().HasMaxLength(100);
            //builder.HasOne(SC => SC.Student).WithMany(S => S.Stud_Courses).HasForeignKey(SC => SC.Stud_Id);
        }
    }
}
