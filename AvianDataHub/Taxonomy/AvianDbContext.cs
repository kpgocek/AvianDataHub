using AvianDataHub.Images;
using AvianDataHub.Sources;
using Microsoft.EntityFrameworkCore;

namespace AvianDataHub.Taxonomy;

internal sealed class AvianDbContext(DbContextOptions<AvianDbContext> options)
    : DbContext(options)
{
    public DbSet<Order> Orders => Set<Order>();
    public DbSet<Family> Families => Set<Family>();
    public DbSet<Genus> Genera => Set<Genus>();
    public DbSet<Species> Species => Set<Species>();
    public DbSet<Subspecies> Subspecies => Set<Subspecies>();
    public DbSet<SourceTaxon> SourceTaxa => Set<SourceTaxon>();
    public DbSet<SpeciesSourceTaxon> SpeciesSourceTaxa => Set<SpeciesSourceTaxon>();
    public DbSet<AvonetTraits> AvonetTraits => Set<AvonetTraits>();
    public DbSet<EltonTraits> EltonTraits => Set<EltonTraits>();
    public DbSet<AmnioteTraits> AmnioteTraits => Set<AmnioteTraits>();
    public DbSet<SpeciesImage> SpeciesImages => Set<SpeciesImage>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Order>().HasIndex(o => o.ScientificName).IsUnique();
        modelBuilder.Entity<Family>().HasIndex(f => f.ScientificName).IsUnique();
        modelBuilder.Entity<Genus>().HasIndex(g => g.ScientificName).IsUnique();
        modelBuilder.Entity<Genus>().ComplexProperty(g => g.Nomenclature);

        modelBuilder.Entity<Species>(species =>
        {
            species.HasIndex(s => s.AvibaseId).IsUnique();
            species.HasIndex(s => s.ScientificName).IsUnique();
            species.ComplexProperty(s => s.Nomenclature);
        });

        modelBuilder.Entity<Subspecies>(subspecies =>
        {
            subspecies.HasIndex(s => s.AvibaseId).IsUnique();
            subspecies.ComplexProperty(s => s.Nomenclature);
        });

        // Enums are stored by name so SQL outside this project can read them.
        modelBuilder.Entity<SourceTaxon>(sourceTaxon =>
        {
            sourceTaxon.Property(s => s.Source).HasConversion<string>();
            sourceTaxon.HasIndex(s => new { s.Source, s.SourceKey }).IsUnique();
        });

        modelBuilder.Entity<SpeciesSourceTaxon>(link =>
        {
            link.HasKey(l => new { l.SpeciesId, l.SourceTaxonId });
            link.Property(l => l.MatchMethod).HasConversion<string>();
        });

        modelBuilder.Entity<AvonetTraits>(traits =>
        {
            traits.HasKey(t => t.SourceTaxonId);
            traits.HasOne(t => t.SourceTaxon).WithOne().HasForeignKey<AvonetTraits>(t => t.SourceTaxonId);
        });

        modelBuilder.Entity<EltonTraits>(traits =>
        {
            traits.HasKey(t => t.SourceTaxonId);
            traits.HasOne(t => t.SourceTaxon).WithOne().HasForeignKey<EltonTraits>(t => t.SourceTaxonId);
        });

        modelBuilder.Entity<AmnioteTraits>(traits =>
        {
            traits.HasKey(t => t.SourceTaxonId);
            traits.HasOne(t => t.SourceTaxon).WithOne().HasForeignKey<AmnioteTraits>(t => t.SourceTaxonId);
        });

        modelBuilder.Entity<SpeciesImage>(image =>
        {
            image.HasIndex(i => i.ObjectKey).IsUnique();
            image.HasIndex(i => i.EBirdCode);
            image.HasOne(i => i.Species).WithMany().OnDelete(DeleteBehavior.SetNull);
        });
    }
}
