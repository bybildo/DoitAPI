using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Persistence.Configurations
{
    public class UserSettingsConfiguration : IEntityTypeConfiguration<UserSettings>
    {
        public void Configure(EntityTypeBuilder<UserSettings> builder)
        {
            builder.HasKey(us => us.UserId);

            builder.HasOne(us => us.User)
                   .WithOne(u => u.UserSettings)
                   .HasForeignKey<UserSettings>(us => us.UserId)
                   .OnDelete(DeleteBehavior.Cascade);
        }
    }
}
