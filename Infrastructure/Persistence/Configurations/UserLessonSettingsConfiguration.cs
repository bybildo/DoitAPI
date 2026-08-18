using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Persistence.Configurations
{
    public class UserLessonSettingsConfiguration : IEntityTypeConfiguration<UserLessonSettings>
    {
        public void Configure(EntityTypeBuilder<UserLessonSettings> builder)
        {
            builder.HasKey(x => new { x.UserId, x.LessonId });

            builder.HasIndex(x => new { x.LessonId, x.OpenedAt });

            builder.HasOne(x => x.User)
                .WithMany(x => x.UserLessonSettings)
                .HasForeignKey(x => x.UserId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.HasOne(x => x.Lesson)
                .WithMany(x => x.UserLessonSettings)
                .HasForeignKey(x => x.LessonId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.Property(x => x.MemorizationType).HasConversion<int>();
        }
    }
}
