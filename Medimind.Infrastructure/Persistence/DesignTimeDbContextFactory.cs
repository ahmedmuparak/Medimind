using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Medimind.Infrastructure.Persistence
{
    public class DesignTimeDbContextFactory : IDesignTimeDbContextFactory<MedimindDbContext>
    {
        public MedimindDbContext CreateDbContext(string[] args)
        {
            var connection = Environment.GetEnvironmentVariable("MEDICALCLINIC_CONNECTION")
                ?? "Server=.;Database=MedicalClinicDb;Trusted_Connection=True;TrustServerCertificate=True";

            var options = new DbContextOptionsBuilder<MedimindDbContext>()
                .UseSqlServer(connection)
                .Options;

            return new MedimindDbContext(options);
        }
    }
}
