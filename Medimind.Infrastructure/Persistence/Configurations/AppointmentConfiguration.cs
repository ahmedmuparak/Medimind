using Medimind.Domain.Entities;
using Medimind.Infrastructure.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Medimind.Infrastructure.Persistence.Configurations
{
    public class AppointmentConfiguration : IEntityTypeConfiguration<Appointment>
    {
        public void Configure(EntityTypeBuilder<Appointment> builder)
        {
            builder.Property(x => x.Reason).HasMaxLength(500);
            builder.Property(x => x.FeeAtBooking).HasPrecision(10, 2);
            builder.Property(x => x.CancellationReason).HasMaxLength(300);
            builder.Property(x => x.CancelledByUserId).HasMaxLength(450);
            builder.Property(x => x.CreatedByUserId).HasMaxLength(450).IsRequired();
            builder.Property(x => x.CreatedAt).HasDefaultValueSql("SYSUTCDATETIME()");
            builder.Property(x => x.RowVersion).IsRowVersion(); 

            builder.HasIndex(x => new { x.ClinicId, x.AppointmentDate, x.StartTime })
                .IsUnique()
                .HasFilter("[Status] <> 3")
                .HasDatabaseName("UX_Appointments_ActiveSlot");

            builder.HasIndex(x => new { x.PatientId, x.AppointmentDate })
                .IsDescending(false, true);

            builder.HasIndex(x => new { x.ClinicId, x.AppointmentDate })
                .IncludeProperties(x => new { x.StartTime, x.EndTime, x.Status });

            builder.HasOne(x => x.Patient)
                .WithMany(p => p.Appointments)
                .HasForeignKey(x => x.PatientId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(x => x.Clinic)
                .WithMany(dc => dc.Appointments)
                .HasForeignKey(x => x.ClinicId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne<ApplicationUser>()
                .WithMany()
                .HasForeignKey(x => x.CancelledByUserId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne<ApplicationUser>()
                .WithMany()
                .HasForeignKey(x => x.CreatedByUserId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.ToTable(t =>
            {
                t.HasCheckConstraint("CK_Appointments_Status", "[Status] BETWEEN 0 AND 4");
                t.HasCheckConstraint("CK_Appointments_Time", "[EndTime] > [StartTime]");
                t.HasCheckConstraint("CK_Appointments_Fee", "[FeeAtBooking] >= 0");
                t.HasCheckConstraint("CK_Appointments_Cancel",
                    "[Status] <> 3 OR ([CancelledAt] IS NOT NULL AND [CancelledByUserId] IS NOT NULL)");
            });
        }
    }
}
