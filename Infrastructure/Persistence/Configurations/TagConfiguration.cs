using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Persistence.Configurations
{
    public class TagConfiguration : IEntityTypeConfiguration<Tag>
    {
        public void Configure(EntityTypeBuilder<Tag> builder)
        {
            builder.HasKey(x => x.Id);
            builder.Property(x => x.Id).ValueGeneratedOnAdd();
            builder.Property(x => x.Text).IsRequired().HasMaxLength(50);
            builder.HasIndex(x => x.Text).IsUnique();

            builder.HasIndex(x => x.Text, "IX_Tags_Text_GIN").HasMethod("gin").HasOperators("gin_trgm_ops");
        }
    }
}
