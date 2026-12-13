using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Persistence.Configurations
{
    public class UserLessonActivityConfiguration : IEntityTypeConfiguration<UserLessonActivity>
    {
        public void Configure(EntityTypeBuilder<UserLessonActivity> builder)
        {
            builder.HasKey(x => new { x.UserId, x.LessonId, x.Date });
            builder.HasIndex(x => new { x.UserId, x.Date });

            builder.HasOne(x => x.User)
                .WithMany(x => x.UserLessonActivities)
                .HasForeignKey(x => x.UserId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.HasOne(x => x.Lesson)
                .WithMany(x => x.UserLessonActivities)
                .HasForeignKey(x => x.LessonId)
                .OnDelete(DeleteBehavior.Cascade);
        }
    }
}
