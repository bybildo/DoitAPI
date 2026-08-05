using Domain.Entities;
using Domain.ValueObjects;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.ChangeTracking;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System.Text.Json;

namespace Infrastructure.Persistence.Configurations
{
    public class LessonDraftConfiguration : IEntityTypeConfiguration<LessonDraft>
    {
        public void Configure(EntityTypeBuilder<LessonDraft> builder)
        {
            builder.HasKey(x => x.Id);

            builder.Property(x => x.CreatedAt)
                .IsRequired();

            builder.Property(x => x.Privacy)
                .HasConversion<int>();

            var cardsProperty = builder.Property(x => x.Cards)
                .HasColumnType("jsonb")
                .HasConversion(
                    v => JsonSerializer.Serialize(v, (JsonSerializerOptions?)null),
                    v => JsonSerializer.Deserialize<List<DraftCard>>(
                        v,
                        (JsonSerializerOptions?)null
                    )!);

            cardsProperty.Metadata.SetValueComparer(
                new ValueComparer<List<DraftCard>>(
                    (a, b) => a!.SequenceEqual(b!),
                    c => c.Aggregate(
                        0,
                        (hash, card) => HashCode.Combine(hash, card.GetHashCode())
                    ),
                    c => c.ToList()
                )
            );

            builder.Property(x => x.Tags)
                .HasColumnType("text[]");

            builder.HasOne(x => x.User)
                .WithMany()
                .HasForeignKey(x => x.UserId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.HasIndex(x => x.UserId);
            builder.HasIndex(x => x.CreatedAt);
        }
    }
}
