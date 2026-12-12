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
    public class ScheduleExceptionConfiguration : IEntityTypeConfiguration<ScheduleException>
    {
        public void Configure(EntityTypeBuilder<ScheduleException> builder)
        {
            builder.Property(x => x.Reason).HasMaxLength(200);
            builder.HasIndex(x => new { x.ClinicId, x.ExceptionDate }).IsUnique();

            builder.HasOne(x => x.Clinic)
                .WithMany(dc => dc.Exceptions)
                .HasForeignKey(x => x.ClinicId)
                .OnDelete(DeleteBehavior.Cascade);
        }
    }
}
