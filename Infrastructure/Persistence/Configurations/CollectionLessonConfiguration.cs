using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Persistence.Configurations
{
    public class CollectionLessonConfiguration : IEntityTypeConfiguration<CollectionLesson>
    {
        public void Configure(EntityTypeBuilder<CollectionLesson> builder)
        {
            builder.HasKey(x => new { x.CollectionId, x.LessonId });

            builder.HasOne(x => x.Collection)
                .WithMany(x => x.CollectionLessons)
                .HasForeignKey(x => x.CollectionId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.HasOne(x => x.Lesson)
                .WithMany(x => x.CollectionLessons)
                .HasForeignKey(x => x.LessonId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.Property(x => x.AddedAt).IsRequired();
        }
    }
}
