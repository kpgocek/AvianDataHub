using AvianDataHub.Taxonomy;

namespace AvianDataHub.Sources;

internal enum Source
{
    EBird,
    Avonet,
    EltonTraits,
    Amniote,
}

internal enum MatchMethod
{
    AvibaseId,
    CornellCode,
    ScientificName,
    Crosswalk,
}

/// <summary>One entry of a source, under that source's own taxonomy.</summary>
internal sealed class SourceTaxon
{
    public int Id { get; set; }
    public Source Source { get; set; }

    // eBird species_code, AVONET Avibase.ID1, EltonTraits SpecID, Amniote "genus species".
    // AVONET writes "AVIBASE-…" and AviList "avibase-…": ignore case when matching.
    public required string SourceKey { get; set; }
    public required string ScientificName { get; set; }

    public List<SpeciesSourceTaxon> SpeciesLinks { get; set; } = [];
}

/// <summary>Many-to-many because species are split and lumped between taxonomies.</summary>
internal sealed class SpeciesSourceTaxon
{
    public int SpeciesId { get; set; }
    public Species Species { get; set; } = null!;

    public int SourceTaxonId { get; set; }
    public SourceTaxon SourceTaxon { get; set; } = null!;

    public MatchMethod MatchMethod { get; set; }
}
