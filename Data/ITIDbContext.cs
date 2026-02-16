using ITI.Configurations;
using ITI.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;

namespace ITI.Data
{
    internal class ITIDbContext : DbContext
    {
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer("Server=.;Database=ITI;Trusted_Connection= true;TrustServerCertificate=true");
        }
        override protected void OnModelCreating(ModelBuilder ModelBuilder)
        {

            ModelBuilder.ApplyConfigurationsFromAssembly(typeof(StudentConfig).Assembly);
        }
        public DbSet<Student> Students { get; set; }
        public DbSet<Department> Departments{   get; set;}
        public DbSet<Course> Courses { get; set; }
        public DbSet<Instructor> Instructors { get; set; }

        public DbSet<Topic> Topics { get; set; }

        public DbSet<Stud_Course> Stud_Courses { get; set; }
        public DbSet<Course_Inst__> Course_Insts { get; set; }

    }
}
