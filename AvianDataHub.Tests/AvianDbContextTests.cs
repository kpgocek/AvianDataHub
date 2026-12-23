using AvianDataHub.Images;
using AvianDataHub.Sources;
using AvianDataHub.Taxonomy;
using Microsoft.EntityFrameworkCore;
using Testcontainers.PostgreSql;
using Xunit;

namespace AvianDataHub.Tests;

public sealed class PostgresFixture : IAsyncLifetime
{
    private readonly PostgreSqlContainer _container =
        new PostgreSqlBuilder("postgres:18").Build();

    internal AvianDbContext CreateContext() =>
        new(new DbContextOptionsBuilder<AvianDbContext>()
            .UseNpgsql(_container.GetConnectionString())
            .Options);

    public async ValueTask InitializeAsync()
    {
        await _container.StartAsync();
        await using var db = CreateContext();
        await db.Database.EnsureCreatedAsync();
    }

    public ValueTask DisposeAsync() => _container.DisposeAsync();
}

public sealed class AvianDbContextTests(PostgresFixture postgres) : IClassFixture<PostgresFixture>
{
    private static CancellationToken Token => TestContext.Current.CancellationToken;

    [Fact]
    public async Task One_source_row_can_link_to_several_species()
    {
        await using (var db = postgres.CreateContext())
        {
            db.SourceTaxa.Add(new SourceTaxon
            {
                Source = Source.EltonTraits,
                SourceKey = "split",
                ScientificName = "Old name",
                SpeciesLinks =
                [
                    new() { Species = NewSpecies("split-a"), MatchMethod = MatchMethod.Crosswalk },
                    new() { Species = NewSpecies("split-b"), MatchMethod = MatchMethod.Crosswalk },
                ],
            });
            await db.SaveChangesAsync(Token);
        }

        await using var read = postgres.CreateContext();
        var row = await read.SourceTaxa.Include(s => s.SpeciesLinks)
            .SingleAsync(s => s.SourceKey == "split", Token);
        Assert.Equal(2, row.SpeciesLinks.Count);
    }

    [Fact]
    public async Task One_species_can_link_to_several_rows_of_a_source()
    {
        await using (var db = postgres.CreateContext())
        {
            var species = NewSpecies("lumped");
            foreach (var key in new[] { "lump-1", "lump-2" })
            {
                var row = NewSourceTaxon(Source.Avonet, key);
                row.SpeciesLinks.Add(new() { Species = species, MatchMethod = MatchMethod.AvibaseId });
                db.SourceTaxa.Add(row);
            }

            await db.SaveChangesAsync(Token);
        }

        await using var read = postgres.CreateContext();
        Assert.Equal(2, await read.SpeciesSourceTaxa.CountAsync(l => l.Species.AvibaseId == "lumped", Token));
    }

    [Fact]
    public async Task Source_key_is_unique_only_within_a_source()
    {
        await using var db = postgres.CreateContext();
        db.SourceTaxa.AddRange(NewSourceTaxon(Source.Avonet, "shared"), NewSourceTaxon(Source.Amniote, "shared"));
        await db.SaveChangesAsync(Token);

        db.SourceTaxa.Add(NewSourceTaxon(Source.Avonet, "shared"));
        await Assert.ThrowsAsync<DbUpdateException>(() => db.SaveChangesAsync(Token));
    }

    [Fact]
    public async Task Unmatched_source_row_keeps_its_traits()
    {
        await using (var db = postgres.CreateContext())
        {
            db.AddRange(
                new AvonetTraits { SourceTaxon = NewSourceTaxon(Source.Avonet, "unmatched"), WingLengthMm = 235.2 },
                new EltonTraits { SourceTaxon = NewSourceTaxon(Source.EltonTraits, "unmatched"), DietInvertebratePercent = 10 },
                new AmnioteTraits { SourceTaxon = NewSourceTaxon(Source.Amniote, "unmatched"), EggMassG = 0.25 });
            await db.SaveChangesAsync(Token);
        }

        await using var read = postgres.CreateContext();
        var avonet = await read.AvonetTraits.SingleAsync(t => t.SourceTaxon.SourceKey == "unmatched", Token);
        var elton = await read.EltonTraits.SingleAsync(t => t.SourceTaxon.SourceKey == "unmatched", Token);
        var amniote = await read.AmnioteTraits.SingleAsync(t => t.SourceTaxon.SourceKey == "unmatched", Token);

        Assert.Equal(235.2, avonet.WingLengthMm);
        Assert.Null(avonet.RangeSizeKm2);
        Assert.Equal(10, elton.DietInvertebratePercent);
        Assert.Null(elton.Nocturnal);
        Assert.Equal(0.25, amniote.EggMassG);
        Assert.Null(amniote.IncubationDays);
        Assert.Equal(0, await read.SpeciesSourceTaxa.CountAsync(l => l.SourceTaxon.SourceKey == "unmatched", Token));
    }

    [Fact]
    public async Task Source_names_are_text_and_deletes_remove_only_dependents()
    {
        await using (var db = postgres.CreateContext())
        {
            var row = NewSourceTaxon(Source.Avonet, "cascade");
            row.SpeciesLinks.Add(new() { Species = NewSpecies("cascade"), MatchMethod = MatchMethod.AvibaseId });
            db.AvonetTraits.Add(new AvonetTraits { SourceTaxon = row, MassG = 1 });
            await db.SaveChangesAsync(Token);
        }

        await using var read = postgres.CreateContext();
        Assert.Equal("Avonet/AvibaseId", await read.Database.SqlQueryRaw<string>("""
            SELECT s."Source" || '/' || l."MatchMethod" AS "Value"
            FROM "SourceTaxa" s JOIN "SpeciesSourceTaxa" l ON l."SourceTaxonId" = s."Id"
            WHERE s."SourceKey" = 'cascade'
            """).SingleAsync(Token));

        await read.Species.Where(s => s.AvibaseId == "cascade").ExecuteDeleteAsync(Token);
        Assert.Equal(0, await read.SpeciesSourceTaxa.CountAsync(l => l.SourceTaxon.SourceKey == "cascade", Token));
        var traits = await read.AvonetTraits.AsNoTracking()
            .SingleAsync(t => t.SourceTaxon.SourceKey == "cascade", Token);

        await read.SourceTaxa.Where(s => s.SourceKey == "cascade").ExecuteDeleteAsync(Token);
        Assert.Equal(0, await read.AvonetTraits.CountAsync(t => t.SourceTaxonId == traits.SourceTaxonId, Token));
    }

    [Fact]
    public async Task Species_can_have_several_images()
    {
        await using (var db = postgres.CreateContext())
        {
            var species = NewSpecies("pictured");
            db.SpeciesImages.AddRange(NewImage("images/pictured-1.jpg", species), NewImage("images/pictured-2.jpg", species));
            await db.SaveChangesAsync(Token);
        }

        await using var read = postgres.CreateContext();
        Assert.Equal(2, await read.SpeciesImages.CountAsync(i => i.Species!.AvibaseId == "pictured", Token));
    }

    [Fact]
    public async Task Image_object_key_is_unique()
    {
        await using var db = postgres.CreateContext();
        db.SpeciesImages.Add(NewImage("images/same.jpg"));
        await db.SaveChangesAsync(Token);

        db.SpeciesImages.Add(NewImage("images/same.jpg"));
        await Assert.ThrowsAsync<DbUpdateException>(() => db.SaveChangesAsync(Token));
    }

    [Fact]
    public async Task Image_survives_without_a_species_and_after_its_deletion()
    {
        await using (var db = postgres.CreateContext())
        {
            db.SpeciesImages.AddRange(NewImage("images/unmatched.jpg"), NewImage("images/orphan.jpg", NewSpecies("deleted")));
            await db.SaveChangesAsync(Token);
        }

        await using var read = postgres.CreateContext();
        Assert.Equal(1, await read.Species.Where(s => s.AvibaseId == "deleted").ExecuteDeleteAsync(Token));
        var images = await read.SpeciesImages
            .Where(i => i.ObjectKey == "images/unmatched.jpg" || i.ObjectKey == "images/orphan.jpg")
            .ToListAsync(Token);
        Assert.Equal(2, images.Count);
        Assert.All(images, i => Assert.Null(i.SpeciesId));
    }

    private static SpeciesImage NewImage(string objectKey, Species? species = null) => new()
    {
        ObjectKey = objectKey,
        EBirdCode = "abbboo2",
        CommonsTitle = "Abbott's Booby.jpg",
        License = "CC BY-SA 4.0",
        SourceUrl = "https://commons.wikimedia.org/wiki/File:Abbott%27s_Booby.jpg",
        Species = species,
    };

    private static SourceTaxon NewSourceTaxon(Source source, string key) =>
        new() { Source = source, SourceKey = key, ScientificName = key };

    private static Species NewSpecies(string id) => new()
    {
        AvibaseId = id,
        ScientificName = id,
        EnglishName = id,
        Range = "",
        Nomenclature = NewNomenclature(),
        Genus = new Genus
        {
            ScientificName = id,
            Nomenclature = NewNomenclature(),
            Family = new Family
            {
                ScientificName = id,
                EnglishName = id,
                Order = new Order { ScientificName = id, EnglishName = id },
            },
        },
    };

    private static Nomenclature NewNomenclature() =>
        new() { Authority = "", BibliographicDetails = "", Protonym = "" };
}
