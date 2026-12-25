using Microsoft.EntityFrameworkCore;
using ReligiousTexts.Application.Common.Persistence;
using ReligiousTexts.Domain.Corpus;
using ReligiousTexts.Domain.Ingestion;
using ReligiousTexts.Domain.Library;
using ReligiousTexts.Domain.Search;
using ReligiousTexts.Domain.Sources;
using ReligiousTexts.Domain.TextualHistory;

namespace ReligiousTexts.Infrastructure.Persistence;

/// <summary>
/// The one application DbContext (D-089, PERSISTENCE_DESIGN §3): the <c>public</c> schema of the dedicated
/// ReligiousTexts database (D-098), snake_case names, configurations from <c>Persistence/Configurations</c>.
/// </summary>
public sealed class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options), IAppDbContext
{
    public DbSet<Dataset> Datasets => Set<Dataset>();

    public DbSet<DatasetVersion> DatasetVersions => Set<DatasetVersion>();

    public DbSet<SourceFile> SourceFiles => Set<SourceFile>();

    public DbSet<RightsEvaluation> RightsEvaluations => Set<RightsEvaluation>();

    public DbSet<UsageVerdict> UsageVerdicts => Set<UsageVerdict>();

    public DbSet<BibliographicReference> BibliographicReferences => Set<BibliographicReference>();

    public DbSet<Work> Works => Set<Work>();

    public DbSet<Tradition> Traditions => Set<Tradition>();

    public DbSet<WorkTraditionAssociation> WorkTraditionAssociations => Set<WorkTraditionAssociation>();

    public DbSet<Collection> Collections => Set<Collection>();

    public DbSet<CollectionMember> CollectionMembers => Set<CollectionMember>();

    public DbSet<ReferenceScheme> ReferenceSchemes => Set<ReferenceScheme>();

    public DbSet<WorkCanonicalScheme> WorkCanonicalSchemes => Set<WorkCanonicalScheme>();

    public DbSet<WorkReferenceName> WorkReferenceNames => Set<WorkReferenceName>();

    public DbSet<DatingHypothesis> DatingHypotheses => Set<DatingHypothesis>();
    public DbSet<EditorialText> EditorialTexts => Set<EditorialText>();

    public DbSet<SegmentLocatorSet> SegmentLocatorSets => Set<SegmentLocatorSet>();

    public DbSet<RevisionCharacterCount> RevisionCharacterCounts => Set<RevisionCharacterCount>();

    public DbSet<SegmentLocator> SegmentLocators => Set<SegmentLocator>();

    public DbSet<Publication> Publications => Set<Publication>();

    public DbSet<PublicationDateClaim> PublicationDateClaims => Set<PublicationDateClaim>();

    public DbSet<TextVersion> TextVersions => Set<TextVersion>();

    public DbSet<TextVersionRevision> Revisions => Set<TextVersionRevision>();

    public DbSet<Division> Divisions => Set<Division>();

    public DbSet<Segment> Segments => Set<Segment>();

    public DbSet<ImportRun> ImportRuns => Set<ImportRun>();

    public DbSet<ImportJob> ImportJobs => Set<ImportJob>();

    public DbSet<ImportJobEvent> ImportJobEvents => Set<ImportJobEvent>();

    public DbSet<Witness> Witnesses => Set<Witness>();

    public DbSet<WitnessAttestation> WitnessAttestations => Set<WitnessAttestation>();

    public DbSet<WitnessHolding> WitnessHoldings => Set<WitnessHolding>();

    public DbSet<WitnessDateClaim> WitnessDateClaims => Set<WitnessDateClaim>();

    public DbSet<RevisionCoverage> RevisionCoverages => Set<RevisionCoverage>();

    public DbSet<RevisionSearchData> RevisionSearchData => Set<RevisionSearchData>();

    public DbSet<SegmentSearchData> SegmentSearchData => Set<SegmentSearchData>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.HasDefaultSchema("public");
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(AppDbContext).Assembly);
    }

    protected override void ConfigureConventions(ModelConfigurationBuilder configurationBuilder)
    {
        // Authentic strings are never length-limited (PERSISTENCE_DESIGN §8).
        configurationBuilder.Properties<string>().HaveColumnType("text");
    }
}
