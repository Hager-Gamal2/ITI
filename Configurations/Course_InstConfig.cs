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
    public  class Course_InstConfig : IEntityTypeConfiguration<Course_Inst__>
    {
        public void Configure(EntityTypeBuilder<Course_Inst__> builder)
        {
            builder.HasKey(CI=>new { CI.Course_ID, CI.Inst_ID });
            builder.Property(CI=>CI.Evaluate).HasMaxLength(10).IsRequired();
        }
    }
}
