using Medimind.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Medimind.Infrastructure.Persistence.Configurations
{
    public class SpecialtyConfiguration : IEntityTypeConfiguration<Specialty>
    {
        public void Configure(EntityTypeBuilder<Specialty> builder)
        {
            builder.Property(x => x.Name).HasMaxLength(100).IsRequired();
            builder.Property(x => x.Description).HasMaxLength(500);
            builder.HasIndex(x => x.Name).IsUnique();

            builder.HasData(
                new Specialty { Id = 1, Name = "باطنة"},
                new Specialty { Id = 2, Name = "أطفال",},
                new Specialty { Id = 3, Name = "نساء وتوليد" },
                new Specialty { Id = 4, Name = "جلدية" },
                new Specialty { Id = 5, Name = "عظام" },
                new Specialty { Id = 6, Name = "قلب وأوعية دموية" },
                new Specialty { Id = 7, Name = "أنف وأذن وحنجرة" },
                new Specialty { Id = 8, Name = "عيون" },
                new Specialty { Id = 9, Name = "أسنان" },
                new Specialty { Id = 10, Name = "مخ وأعصاب" },
                new Specialty { Id = 11, Name = "مسالك بولية" },
                new Specialty { Id = 12, Name = "نفسية" });
        }
    }
}
