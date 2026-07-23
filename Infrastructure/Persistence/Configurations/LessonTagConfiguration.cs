using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Persistence.Configurations
{
    public class LessonTagConfiguration : IEntityTypeConfiguration<LessonTag>
    {
        public void Configure(EntityTypeBuilder<LessonTag> builder)
        {
            builder.HasKey(x => new { x.LessonId, x.TagId });

            builder.HasOne(x => x.Lesson)
                .WithMany(x => x.LessonTags)
                .HasForeignKey(x => x.LessonId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.HasOne(x => x.Tag)
                .WithMany(t => t.LessonTags)
                .HasForeignKey(x => x.TagId)
                .OnDelete(DeleteBehavior.Cascade);
        }
    }
}
