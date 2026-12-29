using Domain.Entities.Witdgets;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.ChangeTracking;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System.Text.Json;

namespace Infrastructure.Persistence.Configurations
{
    public class DailyPollConfiguration : IEntityTypeConfiguration<DailyPoll>
    {
        public void Configure(EntityTypeBuilder<DailyPoll> builder)
        {
            builder.HasIndex(x => x.Date)
                .IsUnique()
                .HasFilter("\"Date\" IS NOT NULL");

            builder.Property(x => x.QuestionTranslations)
                .HasColumnType("jsonb")
                .HasConversion(
                    v => JsonSerializer.Serialize(v, (JsonSerializerOptions?)null),
                    v => JsonSerializer.Deserialize<Dictionary<string, string>>(v, (JsonSerializerOptions?)null) ?? new(),
                    CreateDictionaryComparer());
        }

        internal static ValueComparer<Dictionary<string, string>> CreateDictionaryComparer() =>
            new(
                (c1, c2) => JsonSerializer.Serialize(c1, (JsonSerializerOptions?)null) == JsonSerializer.Serialize(c2, (JsonSerializerOptions?)null),
                c => c == null ? 0 : JsonSerializer.Serialize(c, (JsonSerializerOptions?)null).GetHashCode(),
                c => JsonSerializer.Deserialize<Dictionary<string, string>>(JsonSerializer.Serialize(c, (JsonSerializerOptions?)null), (JsonSerializerOptions?)null)!
            );
    }

    public class DailyPollOptionConfiguration : IEntityTypeConfiguration<DailyPollOption>
    {
        public void Configure(EntityTypeBuilder<DailyPollOption> builder)
        {
            builder.Property(x => x.TextTranslations)
                .HasColumnType("jsonb")
                .HasConversion(
                    v => JsonSerializer.Serialize(v, (JsonSerializerOptions?)null),
                    v => JsonSerializer.Deserialize<Dictionary<string, string>>(v, (JsonSerializerOptions?)null) ?? new(),
                    DailyPollConfiguration.CreateDictionaryComparer());

            builder.HasOne(x => x.DailyPoll)
                .WithMany(x => x.Options)
                .HasForeignKey(x => x.DailyPollId)
                .OnDelete(DeleteBehavior.Cascade);
        }
    }

    public class DailyPollVoteConfiguration : IEntityTypeConfiguration<DailyPollVote>
    {
        public void Configure(EntityTypeBuilder<DailyPollVote> builder)
        {
            builder.HasKey(x => new { x.DailyPollId, x.UserId });

            builder.HasOne(x => x.DailyPoll)
                .WithMany(x => x.Votes)
                .HasForeignKey(x => x.DailyPollId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.HasOne(x => x.User)
                .WithMany(u => u.DailyPollVotes)
                .HasForeignKey(x => x.UserId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.HasOne(x => x.DailyPollOption)
                .WithMany()
                .HasForeignKey(x => x.DailyPollOptionId)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
