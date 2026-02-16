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
    internal class InstructorConfig : IEntityTypeConfiguration<Instructor>
    {
        public void Configure(EntityTypeBuilder<Instructor> builder)
        {
            builder.HasKey(I => I.InstructorId);
            builder.Property(I => I.InstructorId).UseIdentityColumn(20,20);
            builder.Property(I => I.InstructorName).HasMaxLength(100).IsRequired();
            builder.Property(I => I.Salary).HasPrecision(10, 2)
                .IsRequired();
            builder.Property(I => I.Address).HasMaxLength(200)
                .IsRequired(false);
            builder.Property(I => I.HourRateBouns).HasPrecision(10, 2)
                .HasDefaultValue(0);
            builder.HasOne(i => i.TeachingDepartment)
                .WithMany(d => d.Instructors)
                .HasForeignKey(i => i.Dept_ID)
                .OnDelete(DeleteBehavior.NoAction)
                .IsRequired();

        }
    }
}
