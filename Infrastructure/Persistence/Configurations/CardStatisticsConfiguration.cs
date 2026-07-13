using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Persistence.Configurations
{
    public class CardStatisticsConfiguration : IEntityTypeConfiguration<CardStatistics>
    {
        public void Configure(EntityTypeBuilder<CardStatistics> builder)
        {
            builder.HasKey(c => c.Id);
            builder.Property(c => c.Id).ValueGeneratedOnAdd();

            builder.HasOne(c => c.User)
                   .WithMany()
                   .HasForeignKey(c => c.UserId)
                   .OnDelete(DeleteBehavior.Cascade)
                   .IsRequired();

            builder.HasOne(c => c.Card)
                   .WithMany()
                   .HasForeignKey(c => c.CardId)
                   .OnDelete(DeleteBehavior.Cascade)
                   .IsRequired();

            builder.Property(c => c.FirstReview)
                   .HasColumnType("timestamp with time zone")
                   .IsRequired();

            builder.Property(c => c.LastReview)
                   .HasColumnType("timestamp with time zone")
                   .IsRequired();

            builder.Property(c => c.Due)
                   .HasColumnType("timestamp with time zone")
                   .IsRequired();

            builder.Property(c => c.Status)
                   .HasConversion<int>()
                   .IsRequired();

            builder.Property(c => c.Stability).IsRequired();
            builder.Property(c => c.Difficulty).IsRequired();
            builder.Property(c => c.CorrectAnswer).IsRequired();
            builder.Property(c => c.Progress).IsRequired();
            builder.Property(c => c.IncorrectAnswer).IsRequired();

            builder.HasIndex(c => new { c.UserId, c.Due })
                   .HasDatabaseName("IX_CardStatistics_UserId_Due");
        }
    }
}
