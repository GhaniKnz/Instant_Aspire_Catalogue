namespace Aspire.WebApp.Clients;

using System.ComponentModel.DataAnnotations;

// dto light pour afficher le cata
public sealed record GameSummary(
    int Id,
    string Title,
    string Subtitle,
    string Platform,
    string Genre,
    string Publisher,
    DateOnly? ReleaseDate,
    decimal? Price,
    string CoverUrl,
    string ThumbnailUrl,
    string DescriptionShort,
    string Tags,
    string? GalleryUrls,
    string? Editions,
    string? FeatureList
);

// dto detail pour la page jeu
public sealed record GameDetail(
    int Id,
    string Title,
    string Subtitle,
    string Platform,
    string Genre,
    string Publisher,
    DateOnly? ReleaseDate,
    decimal? Price,
    string ThumbnailUrl,
    string CoverUrl,
    string DescriptionShort,
    string? DescriptionLong,
    string Tags,
    string? GalleryUrls,
    string? Editions,
    string? FeatureList
);

// payload pour add/edit un jeu
public sealed class SaveGameRequest
{
    [Required]
    [MaxLength(200)]
    public string Title { get; set; } = string.Empty;

    [Required]
    [MaxLength(200)]
    public string Subtitle { get; set; } = string.Empty;

    [Required]
    [MaxLength(120)]
    public string Platform { get; set; } = string.Empty;

    [Required]
    [MaxLength(120)]
    public string Genre { get; set; } = string.Empty;

    [Required]
    [MaxLength(120)]
    public string Publisher { get; set; } = string.Empty;

    public DateOnly? ReleaseDate { get; set; }

    [Range(0, 1000)]
    public decimal? Price { get; set; }

    [Required]
    [MaxLength(500)]
    [Url]
    public string ThumbnailUrl { get; set; } = string.Empty;

    [Required]
    [MaxLength(500)]
    [Url]
    public string CoverUrl { get; set; } = string.Empty;

    [Required]
    [MaxLength(350)]
    public string DescriptionShort { get; set; } = string.Empty;

    [MaxLength(4000)]
    public string? DescriptionLong { get; set; }

    [MaxLength(300)]
    public string Tags { get; set; } = string.Empty;

    [MaxLength(1500)]
    public string? GalleryUrls { get; set; }

    [MaxLength(2000)]
    public string? Editions { get; set; }

    [MaxLength(2000)]
    public string? FeatureList { get; set; }
}

// filtres du cata quand on call l'api
public sealed class GameFilter
{
    public string? Search { get; set; }

    public string? Platform { get; set; }

    public string? Genre { get; set; }

    public string? Publisher { get; set; }

    public DateOnly? MinReleaseDate { get; set; }

    public DateOnly? MaxReleaseDate { get; set; }

    public decimal? MinPrice { get; set; }

    public decimal? MaxPrice { get; set; }

    public string? Tags { get; set; }
}

public static class GameModelExtensions
{
    public static GameSummary ToSummary(this GameDetail detail) =>
        new(
            detail.Id,
            detail.Title,
            detail.Subtitle,
            detail.Platform,
            detail.Genre,
            detail.Publisher,
            detail.ReleaseDate,
            detail.Price,
            detail.CoverUrl,
            detail.ThumbnailUrl,
            detail.DescriptionShort,
            detail.Tags,
            detail.GalleryUrls,
            detail.Editions,
            detail.FeatureList
        );
}
