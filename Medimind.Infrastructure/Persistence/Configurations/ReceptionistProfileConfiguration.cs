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
    public class ReceptionistProfileConfiguration : IEntityTypeConfiguration<ReceptionistProfile>
    {
        public void Configure(EntityTypeBuilder<ReceptionistProfile> builder)
        {
            builder.Property(x => x.UserId).HasMaxLength(450).IsRequired();
            builder.Property(x => x.CreatedAt).HasDefaultValueSql("SYSUTCDATETIME()");

            builder.HasIndex(x => x.UserId);

            builder.HasOne(x => x.Doctor)
                .WithOne(d => d.ReceptionistProfile)
                .HasForeignKey<ReceptionistProfile>(x => x.DoctorId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne<ApplicationUser>()
                .WithMany()
                .HasForeignKey(x => x.UserId)
                .OnDelete(DeleteBehavior.Cascade);
        }
    }
}
