namespace AvianDataHub.Sources;

// One row per source entry. Missing-value markers (AVONET "NA", Amniote -999) are stored as null.

/// <summary>Columns of the "AVONET1_BirdLife" worksheet.</summary>
internal sealed class AvonetTraits
{
    public int SourceTaxonId { get; set; }
    public SourceTaxon SourceTaxon { get; set; } = null!;

    public double? BeakLengthCulmenMm { get; set; }
    public double? BeakLengthNaresMm { get; set; }
    public double? BeakWidthMm { get; set; }
    public double? BeakDepthMm { get; set; }
    public double? TarsusLengthMm { get; set; }
    public double? WingLengthMm { get; set; }
    public double? KippsDistanceMm { get; set; }
    public double? Secondary1Mm { get; set; }
    public double? HandWingIndex { get; set; }
    public double? TailLengthMm { get; set; }
    public double? MassG { get; set; }
    public string? MassSource { get; set; }

    // True when some measurements were copied from ReferenceSpecies instead of measured.
    public bool? Inference { get; set; }
    public string? TraitsInferred { get; set; }
    public string? ReferenceSpecies { get; set; }

    public string? Habitat { get; set; }
    public int? HabitatDensity { get; set; } // 1 dense, 2 semi-open, 3 open
    public int? Migration { get; set; } // 1 sedentary, 2 partial, 3 migratory
    public string? TrophicLevel { get; set; }
    public string? TrophicNiche { get; set; }
    public string? PrimaryLifestyle { get; set; }

    public double? MinLatitude { get; set; }
    public double? MaxLatitude { get; set; }
    public double? CentroidLatitude { get; set; }
    public double? CentroidLongitude { get; set; }
    public double? RangeSizeKm2 { get; set; }
}

/// <summary>Columns of EltonTraits BirdFuncDat.txt; diet shares sum to 100, foraging shares to 99 or 100.</summary>
internal sealed class EltonTraits
{
    public int SourceTaxonId { get; set; }
    public SourceTaxon SourceTaxon { get; set; } = null!;

    public int? DietInvertebratePercent { get; set; }
    public int? DietMammalBirdPercent { get; set; }
    public int? DietReptileAmphibianPercent { get; set; }
    public int? DietFishPercent { get; set; }
    public int? DietUnknownVertebratePercent { get; set; }
    public int? DietScavengePercent { get; set; }
    public int? DietFruitPercent { get; set; }
    public int? DietNectarPercent { get; set; }
    public int? DietSeedPercent { get; set; }
    public int? DietOtherPlantPercent { get; set; }
    public string? DietCategory { get; set; }
    public string? DietCertainty { get; set; } // A best to C; D1 and D2 are genus and family typical values

    public int? ForagingBelowWaterPercent { get; set; }
    public int? ForagingWaterSurfacePercent { get; set; }
    public int? ForagingGroundPercent { get; set; }
    public int? ForagingUnderstoryPercent { get; set; }
    public int? ForagingMidHighPercent { get; set; }
    public int? ForagingCanopyPercent { get; set; }
    public int? ForagingAerialPercent { get; set; }
    public bool? ForagingIsSpeciesLevel { get; set; }

    public bool? PelagicSpecialist { get; set; }
    public bool? Nocturnal { get; set; }

    public double? BodyMassG { get; set; }
    public string? BodyMassSource { get; set; }
    public bool? BodyMassIsSpeciesLevel { get; set; }
}

/// <summary>Columns of the Amniote life-history database that have any bird values.</summary>
internal sealed class AmnioteTraits
{
    public int SourceTaxonId { get; set; }
    public SourceTaxon SourceTaxon { get; set; } = null!;

    public double? FemaleMaturityDays { get; set; }
    public double? MaleMaturityDays { get; set; }
    public double? NoSexMaturityDays { get; set; }
    public double? ClutchSize { get; set; }
    public double? ClutchesPerYear { get; set; }
    public double? InterbirthIntervalYears { get; set; }
    public double? IncubationDays { get; set; }
    public double? FledgingAgeDays { get; set; }
    public double? LongevityYears { get; set; }
    public double? MaximumLongevityYears { get; set; }

    public double? AdultBodyMassG { get; set; }
    public double? FemaleBodyMassG { get; set; }
    public double? MaleBodyMassG { get; set; }
    public double? NoSexBodyMassG { get; set; }
    public double? HatchingMassG { get; set; }
    public double? FledgingMassG { get; set; }
    public double? EggMassG { get; set; }
    public double? EggWidthMm { get; set; }
    public double? EggLengthMm { get; set; }
    public double? AdultSnoutVentLengthCm { get; set; }
}
