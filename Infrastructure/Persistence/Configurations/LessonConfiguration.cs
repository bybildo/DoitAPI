using Domain.Constants;
using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Persistence.Configurations
{
    public class LessonConfiguration : IEntityTypeConfiguration<Lesson>
    {
        public void Configure(EntityTypeBuilder<Lesson> builder)
        {
            builder.HasKey(x => x.Id);
            builder.Property(x => x.Id).ValueGeneratedOnAdd();

            builder.HasIndex(x => x.PublicId).IsUnique();
            builder.Property(x => x.PublicId).IsRequired();

            builder.HasOne(x => x.User)
                .WithMany(x => x.Lessons)
                .HasForeignKey(x => x.UserId)
                .OnDelete(DeleteBehavior.SetNull);

            builder.HasOne(x => x.Topic)
                 .WithMany(t => t.Lessons)
                 .HasForeignKey(x => x.TopicId)
                 .OnDelete(DeleteBehavior.Restrict);

            builder.Property(x => x.CardsCount).IsRequired();

            builder.Property(x => x.Title)
                .IsRequired()
                .HasMaxLength(LessonConstants.MaxTitleLength);

            builder.Property(x => x.Description)
                .HasMaxLength(LessonConstants.MaxDescriptionLength);

            builder.OwnsOne(x => x.LanguageDirection, ld =>
            {
                ld.Property(p => p.FromLanguage).HasColumnName("FromLanguage");
                ld.Property(p => p.ToLanguage).HasColumnName("ToLanguage");
            });

            builder.Property(x => x.CreatedAt)
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .ValueGeneratedOnAdd();

            builder.Property(x => x.UpdatedAt)
                .HasDefaultValueSql("CURRENT_TIMESTAMP");

            builder.HasOne(x => x.CopyFrom)
                .WithMany()
                .HasForeignKey(x => x.CopyFromId)
                .OnDelete(DeleteBehavior.SetNull);

            builder.Property(x => x.Privacy).HasConversion<byte>().IsRequired();
            builder.Property(x => x.ImageUrl).HasMaxLength(500);
            builder.Property(x => x.Password).HasMaxLength(LessonConstants.MaxPasswordLength);

            builder.HasQueryFilter(x => x.DeletedAt == null);

            builder.Metadata.SetPropertyAccessMode(PropertyAccessMode.Field);

            builder.HasIndex(x => x.Title, "IX_Lessons_Title_GIN").HasMethod("gin").HasOperators("gin_trgm_ops");
        }
    }
}
