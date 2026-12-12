using Medimind.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace MedicalClinic.Infrastructure.Persistence.Configurations;

public class ClinicConfiguration : IEntityTypeConfiguration<Clinic>
{
    public void Configure(EntityTypeBuilder<Clinic> builder)
    {
        builder.Property(x => x.Name).HasMaxLength(150).IsRequired();
        builder.Property(x => x.Address).HasMaxLength(300).IsRequired();
        builder.Property(x => x.Phone).HasMaxLength(20);
        builder.Property(x => x.Latitude).HasPrecision(9, 6);
        builder.Property(x => x.Longitude).HasPrecision(9, 6);
        builder.Property(x => x.ConsultationFee).HasPrecision(10, 2);
        builder.Property(x => x.CreatedAt).HasDefaultValueSql("SYSUTCDATETIME()");

        builder.HasIndex(x => x.CityId).HasFilter("[IsActive] = 1");

        builder.HasOne(x => x.City)
            .WithMany()
            .HasForeignKey(x => x.CityId)
            .OnDelete(DeleteBehavior.Restrict);


        builder.HasOne(x => x.Doctor)
            .WithOne(d => d.Clinic)
            .HasForeignKey<Clinic>(x => x.DoctorId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.ToTable(t =>
        {
            t.HasCheckConstraint("CK_Clinics_Lat", "[Latitude] IS NULL OR [Latitude] BETWEEN -90 AND 90");
            t.HasCheckConstraint("CK_Clinics_Lng", "[Longitude] IS NULL OR [Longitude] BETWEEN -180 AND 180");
            t.HasCheckConstraint("CK_Clinics_Fee", "[ConsultationFee] >= 0");
            t.HasCheckConstraint("CK_Clinics_Slot", "[SlotDurationMinutes] BETWEEN 5 AND 240");
        });
    }
}