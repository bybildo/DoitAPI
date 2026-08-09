using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using DocumentFormat.OpenXml.Spreadsheet;

namespace Infrastructure.Persistence.Configurations
{
    public class CollocationAudioConfiguration
    {
        public CollocationAudioConfiguration(EntityTypeBuilder<CollocationAudio> builder)
        {
            builder.HasKey(x => x.Id);
            builder.Property(x => x.Id).ValueGeneratedOnAdd();

            builder.HasOne(x => x.Collocation)
                .WithMany(x => x.CollocationAudios)
                .HasForeignKey(x => x.CollocationId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.Property(x => x.Url).HasMaxLength(500).IsRequired();
            builder.Property(x => x.SpeechLanguageCode).HasMaxLength(10).IsRequired();
            builder.Property(x => x.VoiceName).HasMaxLength(100).IsRequired();
        }
    }
}
