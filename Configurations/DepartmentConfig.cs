using ITI.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITI.Configurations
{
    internal class DepartmentConfig : IEntityTypeConfiguration<Department>
    {
        public void Configure(Microsoft.EntityFrameworkCore.Metadata.Builders.EntityTypeBuilder<Department> builder)
        {
            builder.HasKey(D => D.DeptId);
            builder.Property(D => D.DeptId).UseIdentityColumn(10, 10);
            builder.Property(D => D.DeptName).HasMaxLength(50).IsRequired();
            builder.HasOne(d => d.Instructor)
                .WithOne(i => i.HeadOfDepartment)
                .HasForeignKey<Department>(d => d.Ins_ID)
                .IsRequired(false);

        }
    }
}
