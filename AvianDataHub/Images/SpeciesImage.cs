using AvianDataHub.Taxonomy;

namespace AvianDataHub.Images;

/// <summary>An image file in object storage, with the credit its licence requires.</summary>
internal sealed class SpeciesImage
{
    public int Id { get; set; }

    // Key inside the bucket, e.g. "images/abbboo2.jpg". Never a URL: the bucket is private and signed URLs expire.
    public required string ObjectKey { get; set; }

    // Kept beside SpeciesId because some codes are eBird groups with no AviList species.
    public required string EBirdCode { get; set; }

    public required string CommonsTitle { get; set; }
    public required string License { get; set; }
    public string? LicenseUrl { get; set; }
    public string? Author { get; set; }
    public string? Credit { get; set; }
    public required string SourceUrl { get; set; }

    public int? SpeciesId { get; set; }
    public Species? Species { get; set; }
}
