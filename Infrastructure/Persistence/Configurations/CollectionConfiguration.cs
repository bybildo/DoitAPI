using Domain.Constants;
using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Persistence.Configurations
{
    public class CollectionConfiguration : IEntityTypeConfiguration<Collection>
    {
        public void Configure(EntityTypeBuilder<Collection> builder)
        {
            builder.HasKey(x => x.Id);
            builder.Property(x => x.Id).ValueGeneratedOnAdd();

            builder.HasIndex(x => x.PublicId).IsUnique();
            builder.Property(x => x.PublicId).IsRequired();

            builder.HasOne(x => x.User)
                .WithMany()
                .HasForeignKey(x => x.UserId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.HasOne(x => x.ParentCollection)
                .WithMany(x => x.ChildCollections)
                .HasForeignKey(x => x.ParentCollectionId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.Property(x => x.Title)
                .IsRequired()
                .HasMaxLength(LessonConstants.MaxTitleLength);

            builder.Property(x => x.Description)
                .HasMaxLength(LessonConstants.MaxDescriptionLength);

            builder.Property(x => x.Level)
                .IsRequired();

            builder.Property(x => x.PrivacyType)
                .HasConversion<byte>()
                .IsRequired();

            builder.HasOne(x => x.CopyFrom)
             .WithMany()
             .HasForeignKey(x => x.CopyFromId)
             .OnDelete(DeleteBehavior.SetNull);

            builder.Property(x => x.CreatedAt).IsRequired();

            builder.Metadata.SetPropertyAccessMode(PropertyAccessMode.Field);

            builder.HasIndex(x => x.Title, "IX_Collections_Title_GIN").HasMethod("gin").HasOperators("gin_trgm_ops");
        }
    }
}