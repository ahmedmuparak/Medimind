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
    public class DoctorConfiguration : IEntityTypeConfiguration<Doctor>
    {
        public void Configure(EntityTypeBuilder<Doctor> builder)
        {
            builder.Property(x => x.UserId).HasMaxLength(450).IsRequired();
            builder.Property(x => x.LicenseNumber).HasMaxLength(50).IsRequired();
            builder.Property(x => x.Bio).HasMaxLength(2000);
            builder.Property(x => x.PhotoUrl).HasMaxLength(500);
            builder.Property(x => x.VerifiedByUserId).HasMaxLength(450);

            builder.HasIndex(x => x.UserId).IsUnique();
            builder.HasIndex(x => x.LicenseNumber).IsUnique();
            builder.HasIndex(x => new { x.SpecialtyId, x.VerificationStatus });

            builder.HasOne<ApplicationUser>()
                .WithMany()
                .HasForeignKey(x => x.UserId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.HasOne<ApplicationUser>()
                .WithMany()
                .HasForeignKey(x => x.VerifiedByUserId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(x => x.Specialty)
                .WithMany()
                .HasForeignKey(x => x.SpecialtyId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.ToTable(t =>
            {
                t.HasCheckConstraint("CK_Doctors_VerStatus", "[VerificationStatus] IN (0,1,2)");
                t.HasCheckConstraint("CK_Doctors_VerFields",
                    "[VerificationStatus] = 0 OR ([VerifiedAt] IS NOT NULL AND [VerifiedByUserId] IS NOT NULL)");
            });
        }
    }
}
