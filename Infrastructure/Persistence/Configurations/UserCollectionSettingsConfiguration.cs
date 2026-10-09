using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Persistence.Configurations
{
    public class UserCollectionSettingsConfiguration : IEntityTypeConfiguration<UserCollectionSettings>
    {
        public void Configure(EntityTypeBuilder<UserCollectionSettings> builder)
        {
            builder.HasKey(x => new { x.UserId, x.CollectionId });
            builder.HasIndex(x => new { x.CollectionId, x.OpenedAt });

            builder.HasOne(x => x.User)
                .WithMany(x => x.UserCollectionSettings)
                .HasForeignKey(x => x.UserId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.HasOne(x => x.Collection)
                .WithMany(x => x.UserCollectionSettings)
                .HasForeignKey(x => x.CollectionId)
                .OnDelete(DeleteBehavior.Cascade);       
        }
    }
}
