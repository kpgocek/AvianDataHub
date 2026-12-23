namespace AvianDataHub.Taxonomy;

// Shape follows the "AviList v2026" worksheet; each class holds only the
// columns AviList fills for that rank. Free-text columns are kept as given.

internal sealed class Order
{
    public int Id { get; set; }
    public int Sequence { get; set; }
    public required string ScientificName { get; set; }
    public required string EnglishName { get; set; }

    public List<Family> Families { get; set; } = [];
}

internal sealed class Family
{
    public int Id { get; set; }
    public int Sequence { get; set; }
    public required string ScientificName { get; set; }
    public required string EnglishName { get; set; }
    public string? EnglishNameClements { get; set; }
    public string? EnglishNameBirdLife { get; set; }
    public string? CornellCode { get; set; }
    public string? ExtinctionStatus { get; set; }

    public int OrderId { get; set; }
    public Order Order { get; set; } = null!;
    public List<Genus> Genera { get; set; } = [];
}

internal sealed class Genus
{
    public int Id { get; set; }
    public int Sequence { get; set; }
    public required string ScientificName { get; set; }
    public required Nomenclature Nomenclature { get; set; }
    public string? Gender { get; set; }
    public string? TypeSpecies { get; set; }
    public string? ExtinctionStatus { get; set; }

    public int FamilyId { get; set; }
    public Family Family { get; set; } = null!;
    public List<Species> Species { get; set; } = [];
}

internal sealed class Species
{
    public int Id { get; set; }
    public int Sequence { get; set; }
    public required string AvibaseId { get; set; }
    public required string ScientificName { get; set; }
    public required Nomenclature Nomenclature { get; set; }
    public required string EnglishName { get; set; }
    public string? EnglishNameClements { get; set; }
    public string? EnglishNameBirdLife { get; set; }
    public required string Range { get; set; }
    public string? ExtinctionStatus { get; set; }
    public string? IucnCategory { get; set; }
    public string? BirdLifeDatazoneUrl { get; set; }
    public string? CornellCode { get; set; }
    public string? BirdsOfTheWorldUrl { get; set; }

    public int GenusId { get; set; }
    public Genus Genus { get; set; } = null!;
    public List<Subspecies> Subspecies { get; set; } = [];
}

internal sealed class Subspecies
{
    public int Id { get; set; }
    public int Sequence { get; set; }
    public required string AvibaseId { get; set; }
    public required string ScientificName { get; set; }
    public required Nomenclature Nomenclature { get; set; }
    public required string Range { get; set; }
    public string? ExtinctionStatus { get; set; }

    public int SpeciesId { get; set; }
    public Species Species { get; set; } = null!;
}

/// <summary>Naming-act columns shared by genus, species and subspecies.</summary>
internal sealed class Nomenclature
{
    public required string Authority { get; set; }
    public required string BibliographicDetails { get; set; }
    public required string Protonym { get; set; }
    public string? TypeLocality { get; set; }
    public string? OriginalDescriptionTitle { get; set; }
    public string? OriginalDescriptionUrl { get; set; }
}
