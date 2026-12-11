using Medimind.Infrastructure.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Medimind.Infrastructure.Persistence
{
    public class MedimindDbContext  : IdentityDbContext<ApplicationUser>
    {
        public MedimindDbContext(DbContextOptions<MedimindDbContext> options)
            : base(options)
        {
            
        }

    }
}
