namespace Aspire.Persistence;

using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

// mapping EF du game, pas hyper propre mais ca roule
public sealed class GameConfiguration : IEntityTypeConfiguration<Game>
{
    public void Configure(EntityTypeBuilder<Game> builder)
    {
        builder.ToTable("T_Games");

        builder.HasKey(game => game.Id);

        builder.Property(game => game.Title)
            .IsRequired()
            .HasMaxLength(200);

        builder.Property(game => game.Subtitle)
            .IsRequired()
            .HasMaxLength(200);

        builder.Property(game => game.Platform)
            .IsRequired()
            .HasMaxLength(100);

        builder.Property(game => game.Genre)
            .IsRequired()
            .HasMaxLength(120);

        builder.Property(game => game.Publisher)
            .IsRequired()
            .HasMaxLength(120);

        builder.Property(game => game.Price)
            .HasPrecision(10, 2);

        builder.Property(game => game.ThumbnailUrl)
            .IsRequired()
            .HasMaxLength(500);

        builder.Property(game => game.CoverUrl)
            .IsRequired()
            .HasMaxLength(500);

        builder.Property(game => game.GalleryUrls)
            .HasMaxLength(1500);

        builder.Property(game => game.Editions)
            .HasMaxLength(2000);

        builder.Property(game => game.FeatureList)
            .HasMaxLength(2000);

        builder.Property(game => game.DescriptionShort)
            .IsRequired()
            .HasMaxLength(350);

        builder.Property(game => game.DescriptionLong)
            .HasMaxLength(2000);

        builder.Property(game => game.Tags)
            .HasMaxLength(300);
    }
}
