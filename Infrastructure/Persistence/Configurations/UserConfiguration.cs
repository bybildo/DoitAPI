using Domain.Constants;
using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Persistence.Configurations
{
    public class UserConfiguration : IEntityTypeConfiguration<User>
    {
        public void Configure(EntityTypeBuilder<User> builder)
        {
            builder.HasKey(x => x.Id);
            builder.Property(x => x.Id).ValueGeneratedOnAdd();
            builder.Property(x => x.Name).IsRequired().HasMaxLength(UserConstants.MAX_NAME_LENGTH);
            builder.Property(x => x.Username).IsRequired().HasMaxLength(UserConstants.MAX_USERNAME_LENGTH);

            builder.HasIndex(x => x.Email).IsUnique();
            builder.HasIndex(x => x.Username).IsUnique();
            builder.HasIndex(x => x.PublicId).IsUnique();

            builder.Property(u => u.Email).IsRequired();
            builder.Property(u => u.PublicId).IsRequired();

            builder.HasIndex(x => x.Name, "IX_Users_Name_GIN").HasMethod("gin").HasOperators("gin_trgm_ops");
            builder.HasIndex(x => x.Username, "IX_Users_Username_GIN").HasMethod("gin").HasOperators("gin_trgm_ops");
        }
    }
}
