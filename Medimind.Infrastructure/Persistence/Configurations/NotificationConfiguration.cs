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
    public class NotificationConfiguration : IEntityTypeConfiguration<Notification>
    {
        public void Configure(EntityTypeBuilder<Notification> builder)
        {
            builder.Property(x => x.UserId).HasMaxLength(450).IsRequired();
            builder.Property(x => x.Title).HasMaxLength(150).IsRequired();
            builder.Property(x => x.Message).HasMaxLength(500).IsRequired();
            builder.Property(x => x.CreatedAt).HasDefaultValueSql("SYSUTCDATETIME()");

            builder.HasIndex(x => new { x.UserId, x.CreatedAt })
                .IsDescending(false, true)
                .HasDatabaseName("IX_Notifications_User");

            builder.HasIndex(x => new { x.UserId, x.CreatedAt })
                .IsDescending(false, true)
                .HasFilter("[IsRead] = 0")
                .HasDatabaseName("IX_Notifications_Unread");

            builder.HasOne<ApplicationUser>()
                .WithMany()
                .HasForeignKey(x => x.UserId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.ToTable(t =>
            {
                t.HasCheckConstraint("CK_Notifications_Type", "[Type] BETWEEN 0 AND 7");
                t.HasCheckConstraint("CK_Notifications_Read", "[IsRead] = 0 OR [ReadAt] IS NOT NULL");
            });
        }
    }
}
