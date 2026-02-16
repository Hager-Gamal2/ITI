using ITI.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITI.Configurations
{
    internal class CourseConfig : IEntityTypeConfiguration<Course>
    {
        public void Configure(EntityTypeBuilder<Course> builder)
        {
            builder.HasKey(c => c.CourseId);
            builder.Property(c => c.CourseId)
                .UseIdentityColumn(100,100);

            builder.Property(c => c.CourseName)
                .IsRequired()
                .HasMaxLength(100);
            builder.Property(c => c.Duration)
                .HasColumnType("int")
                .IsRequired();
            builder.Property(c => c.Description)
                .HasMaxLength(500)
                .IsRequired(false);
            builder.HasOne(c => c.CourseTopic)
                .WithMany(t => t.Courses)
                .HasForeignKey(c => c.Top_ID)
                .OnDelete(DeleteBehavior.NoAction)
                .IsRequired();
        }
    }
}
