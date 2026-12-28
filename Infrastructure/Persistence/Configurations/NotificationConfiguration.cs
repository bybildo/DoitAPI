using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Persistence.Configurations
{
    public class NotificationConfiguration : IEntityTypeConfiguration<Notification>
    {
        public void Configure(EntityTypeBuilder<Notification> builder)
        {
            builder.Property(n => n.PayloadJson).HasColumnType("jsonb").HasDefaultValueSql("'{}'::jsonb");

            builder.Property(n => n.GroupKey)
                .HasMaxLength(128);

            builder.HasOne(n => n.User)
                .WithMany(n => n.UserNotification) 
                .HasForeignKey(n => n.UserId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.HasIndex(n => new { n.UserId, n.CreatedAt }).IsDescending(false, true);

            builder.HasIndex(n => new { n.UserId, n.GroupKey })
                .HasFilter("\"IsRead\" = false AND \"GroupKey\" IS NOT NULL");
        }
    }
}
