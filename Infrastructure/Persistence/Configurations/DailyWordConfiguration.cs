using Domain.Entities.Witdgets;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.ChangeTracking;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System.Text.Json;

namespace Infrastructure.Persistence.Configurations
{
    public class DailyWordConfiguration : IEntityTypeConfiguration<DailyWord>
    {
        public void Configure(EntityTypeBuilder<DailyWord> builder)
        {
            builder.HasIndex(x => x.Date).IsUnique().HasFilter("\"Date\" IS NOT NULL");
            builder.Property(x => x.Translations)
                 .HasColumnType("jsonb")
                 .HasConversion(
                     v => JsonSerializer.Serialize(v, (JsonSerializerOptions?)null),
                     v => JsonSerializer.Deserialize<Dictionary<string, DailyWordTranslation>>(v, (JsonSerializerOptions?)null) ?? new(),
                     new ValueComparer<Dictionary<string, DailyWordTranslation>>(
                         (c1, c2) => JsonSerializer.Serialize(c1, (JsonSerializerOptions?)null) == JsonSerializer.Serialize(c2, (JsonSerializerOptions?)null),
                         c => c == null ? 0 : JsonSerializer.Serialize(c, (JsonSerializerOptions?)null).GetHashCode(),
                         c => JsonSerializer.Deserialize<Dictionary<string, DailyWordTranslation>>(JsonSerializer.Serialize(c, (JsonSerializerOptions?)null), (JsonSerializerOptions?)null)!
                     ));
        }
    }
}
