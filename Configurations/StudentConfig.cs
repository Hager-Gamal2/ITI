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
    internal class StudentConfig : IEntityTypeConfiguration<Student>
    {
        public void Configure(EntityTypeBuilder<Student> builder)
        {
            builder.HasKey(S => S.StdId);
            builder.Property(S=>S.StdId)
                .UseIdentityColumn(1,1);
            builder.Property(S => S.FName)
                .HasColumnName("FirstName")
                .HasMaxLength(50).
                IsRequired();
            builder.Property(S => S.LName)
                .HasColumnName("LastName")
                .HasMaxLength(50).
                IsRequired();
             builder.Property(S => S.Address)
                .HasMaxLength(200);
             builder.Property(S => S.Age)
                .IsRequired();

            builder.HasOne(s => s.StuDepartment)
                .WithMany(d => d.Students)
                .HasForeignKey(s => s.Dep_Id)
                .OnDelete(DeleteBehavior.NoAction)
                .IsRequired();
        }
    }
  }
