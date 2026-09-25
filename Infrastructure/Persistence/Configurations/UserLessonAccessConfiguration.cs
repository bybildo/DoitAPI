using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Persistence.Configurations
{
    public class UserLessonAccessConfiguration : IEntityTypeConfiguration<UserLessonAccess>
    {
        public void Configure(EntityTypeBuilder<UserLessonAccess> builder)
        {
            builder.HasKey(x => new { x.UserId, x.LessonId });

            builder.HasOne(x => x.User)
                .WithMany(x => x.UserLessonAccess)
                .HasForeignKey(x => x.UserId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.HasOne(x => x.Lesson)
                .WithMany(x => x.UserLessonAccess)
                .HasForeignKey(x => x.LessonId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.Property(x => x.AddedAt).IsRequired();
        }
    }
}
