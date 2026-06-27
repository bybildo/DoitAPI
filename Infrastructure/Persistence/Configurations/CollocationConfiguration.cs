using Domain.Constants;
using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Persistence.Configurations
{
    public class CollocationConfiguration : IEntityTypeConfiguration<Collocation>
    {
        public void Configure(EntityTypeBuilder<Collocation> builder)
        {
            builder.HasKey(x => x.Id);
            builder.Property(x => x.Id).ValueGeneratedOnAdd();

            builder.Property(x => x.Text)
                .IsRequired()
                .HasMaxLength(LessonConstants.MaxLetterInCardLength);

            builder.HasIndex(x => x.Text).IsUnique();
        }
    }
}
