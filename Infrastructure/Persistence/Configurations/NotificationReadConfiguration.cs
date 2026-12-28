using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Persistence.Configurations
{
    public class NotificationReadConfiguration : IEntityTypeConfiguration<NotificationRead>
    {
        public void Configure(EntityTypeBuilder<NotificationRead> builder)
        {
            builder.HasKey(nr => new { nr.UserId, nr.NotificationId });

            builder.HasOne(nr => nr.Notification)
                .WithMany(n => n.GlobalReads)
                .HasForeignKey(nr => nr.NotificationId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.HasOne(nr => nr.User)
                .WithMany(u => u.UserGlobalNotification)
                .HasForeignKey(nr => nr.UserId)
                .OnDelete(DeleteBehavior.Cascade);
        }
    }
}
