using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Persistence.Configurations
{
    public class UserCollectionAccessConfiguration : IEntityTypeConfiguration<UserCollectionAccess>
    {
        public void Configure(EntityTypeBuilder<UserCollectionAccess> builder)
        {
            builder.HasKey(x => new { x.UserId, x.CollectionId });

            builder.HasOne(x => x.User)
                .WithMany(x => x.UserCollectionAccess)
                .HasForeignKey(x => x.UserId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.HasOne(x => x.Collection)
                .WithMany(x => x.UserCollectionAccess)
                .HasForeignKey(x => x.CollectionId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.Property(x => x.AddedAt).IsRequired();
        }
    }
}
