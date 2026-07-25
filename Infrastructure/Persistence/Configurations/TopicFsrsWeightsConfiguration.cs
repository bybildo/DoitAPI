using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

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
                   .HasColumnType("double precision[]")
                   .IsRequired();

            builder.HasIndex(t => new { t.UserId, t.TopicId })
                   .IsUnique()
                   .HasDatabaseName("IX_TopicWeights_UserId_TopicId_Unique");
        }
    }
}