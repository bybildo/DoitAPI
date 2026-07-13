using Domain.Constants;
using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Persistence.Configurations
{
    public class ReviewLogConfiguration : IEntityTypeConfiguration<ReviewLog>
    {
        public void Configure(EntityTypeBuilder<ReviewLog> builder)
        {
            builder.HasKey(r => r.Id);
            builder.Property(r => r.Id)
                   .ValueGeneratedOnAdd()
                   .IsRequired();

            builder.HasOne(r => r.CardStatistics)
                   .WithMany()
                   .HasForeignKey(r => r.CardStatisticsId)
                   .OnDelete(DeleteBehavior.Cascade)
                   .IsRequired();

            builder.Property(r => r.Rating)
                   .HasConversion<int>()
                   .IsRequired();

            builder.Property(r => r.State)
                   .HasConversion<int>()
                   .IsRequired();

            builder.Property(r => r.ReviewDate)
                   .HasColumnType("timestamp with time zone")
                   .IsRequired();

            builder.Property(r => r.DurationMs).IsRequired();
            builder.Property(r => r.Stability).IsRequired();
            builder.Property(r => r.Difficulty).IsRequired();
            builder.Property(r => r.ScheduledDays).IsRequired();
            builder.Property(r => r.Progress).IsRequired();

            builder.HasIndex(r => new { r.CardStatisticsId, r.ReviewDate })
                   .HasDatabaseName("IX_ReviewLogs_CardStatisticsId_ReviewDate");
        }
    }
}
