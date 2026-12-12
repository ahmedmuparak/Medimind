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
    public class PrescriptionItemConfiguration : IEntityTypeConfiguration<PrescriptionItem>
    {
        public void Configure(EntityTypeBuilder<PrescriptionItem> builder)
        {
            builder.Property(x => x.MedicineName).HasMaxLength(200).IsRequired();
            builder.Property(x => x.Dosage).HasMaxLength(100).IsRequired();
            builder.Property(x => x.Frequency).HasMaxLength(100).IsRequired();
            builder.Property(x => x.Instructions).HasMaxLength(300);

            builder.HasOne(x => x.Prescription)
                .WithMany(p => p.Items)
                .HasForeignKey(x => x.PrescriptionId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.ToTable(t => t.HasCheckConstraint("CK_PrescriptionItems_Duration",
                "[DurationDays] IS NULL OR [DurationDays] > 0"));
        }
    }
}
