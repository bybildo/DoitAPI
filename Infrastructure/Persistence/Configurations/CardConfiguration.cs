using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Persistence.Configurations
{
    public class CardConfiguration : IEntityTypeConfiguration<Card>
    {
        public void Configure(EntityTypeBuilder<Card> builder)
        {
            builder.HasKey(x => x.Id);
            builder.Property(x => x.Index).IsRequired();
            builder.Property(x => x.Id).ValueGeneratedOnAdd();

            builder.HasOne(x => x.Term)
                .WithMany()
                .HasForeignKey(x => x.TermId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(x => x.Definition)
                .WithMany()
                .HasForeignKey(x => x.DefinitionId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(x => x.Lesson)
                .WithMany(l => l.Cards)
                .HasForeignKey(x => x.LessonId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.Property(x => x.TermImageUrl).HasMaxLength(500);
            builder.Property(x => x.DefinitionImageUrl).HasMaxLength(500);

            builder.HasIndex(x => new { x.LessonId, x.Index }).IsUnique();

            builder.Metadata.SetPropertyAccessMode(PropertyAccessMode.Field);
        }
    }
}
