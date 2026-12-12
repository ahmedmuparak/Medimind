using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Medimind.Infrastructure.Identity;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Medimind.Infrastructure.Persistence.Configurations
{
    public class RoleConfiguration : IEntityTypeConfiguration<IdentityRole>
    {
        public void Configure(EntityTypeBuilder<IdentityRole> builder)
        {
            builder.HasData(
                Role(AppRoles.Patient, "970e8d4a-a1b5-4206-b2a0-16343298970f"),
                Role(AppRoles.Doctor, "825dda9b-9287-4bb6-ae8b-76b6d1fb73a1"),
                Role(AppRoles.Receptionist, "5469b9ff-97da-46ca-b39e-4ae32119ca72"),
                Role(AppRoles.Admin, "4c81ec40-4719-475f-8633-c411ff4734d8"));
        }

        private static IdentityRole Role(string name, string id) => new()
        {
            Id = id,
            Name = name,
            NormalizedName = name.ToUpperInvariant(),
            ConcurrencyStamp = id
        };
    }
}
