using ITI.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITI.Configurations
{
    internal class TopicConfig : IEntityTypeConfiguration<Topic>
    {
        public void Configure(Microsoft.EntityFrameworkCore.Metadata.Builders.EntityTypeBuilder<Topic> builder)
        {
            builder.HasKey(T => T.TopicId);
            builder.Property(T => T.TopicName).HasMaxLength(100)
                .IsRequired();
            builder.HasIndex(T => T.TopicName).IsUnique();
        }
    }
}
