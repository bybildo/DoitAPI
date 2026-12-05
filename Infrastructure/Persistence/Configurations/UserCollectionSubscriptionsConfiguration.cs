using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Persistence.Configurations
{
    public class UserCollectionSubscriptionsConfiguration : IEntityTypeConfiguration<UserCollectionSubscriptions>
    {
        public void Configure(EntityTypeBuilder<UserCollectionSubscriptions> builder)
        {
            builder.HasKey(x => new { x.UserId, x.CollectionId, x.ParentCollectionId});
            builder.HasIndex(x => new { x.CollectionId, x.SignedAt });

            builder.HasOne(x => x.User)
                .WithMany(x => x.UserCollectionSubscriptions)
                .HasForeignKey(x => x.UserId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.HasOne(x => x.Collection)
                .WithMany(x => x.UserCollectionSubscriptions)
                .HasForeignKey(x => x.CollectionId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.HasOne(x => x.ParentCollection)
                .WithMany(x => x.ChildUserCollectionSubscriptions)
                .HasForeignKey(x => x.ParentCollectionId)
                .OnDelete(DeleteBehavior.Cascade);
        }
    }
}
