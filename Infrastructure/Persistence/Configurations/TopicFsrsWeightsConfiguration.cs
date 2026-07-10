using Domain.Constants;
using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System.Text.Json;

namespace Infrastructure.Persistence.Configurations
{
    public class TopicFsrsWeightsConfiguration : IEntityTypeConfiguration<TopicFsrsWeights>
    {
        public void Configure(EntityTypeBuilder<TopicFsrsWeights> builder)
        {
            builder.HasKey(t => t.Id);
            builder.Property(t => t.Id)
                   .ValueGeneratedOnAdd()
                   .IsRequired();

            builder.HasOne(t => t.User)
                   .WithMany()
                   .HasForeignKey(t => t.UserId)
                   .OnDelete(DeleteBehavior.Cascade)
                   .IsRequired();

            builder.HasOne(t => t.Topic)
                   .WithMany()
                   .HasForeignKey(t => t.TopicId)
                   .OnDelete(DeleteBehavior.Cascade)
                   .IsRequired();

            builder.Property(t => t.FsrsWeight)
                   .HasConversion(
                       v => JsonSerializer.Serialize(v, (JsonSerializerOptions)null),
                       v => JsonSerializer.Deserialize<double[]>(v, (JsonSerializerOptions)null)
                   )
                   .HasColumnType("jsonb")
                   .IsRequired();

            builder.HasIndex(t => new { t.UserId, t.TopicId })
                   .IsUnique()
                   .HasDatabaseName("IX_TopicWeights_UserId_TopicId_Unique");
        }
    }
}
