using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.ChangeTracking;
using Microsoft.EntityFrameworkCore.Infrastructure;
using ReligiousTexts.Domain.Corpus;
using ReligiousTexts.Domain.Ingestion;
using ReligiousTexts.Domain.Library;
using ReligiousTexts.Domain.Search;
using ReligiousTexts.Domain.Sources;
using ReligiousTexts.Domain.TextualHistory;

namespace ReligiousTexts.Application.Common.Persistence;

/// <summary>
/// The application's view of the one EF Core context (D-088, R-32): the sets the use cases need and
/// <see cref="SaveChangesAsync"/>. No repositories and no Unit-of-Work wrapper.
/// </summary>
/// <remarks>
/// <see cref="Dataset"/> is the aggregate root of versions, files, rights evaluations, authorizations and verdicts.
/// The sets of those entities are for read queries only; commands change them through the dataset.
/// </remarks>
public interface IAppDbContext
{
    DbSet<Dataset> Datasets { get; }

    DbSet<DatasetVersion> DatasetVersions { get; }

    DbSet<SourceFile> SourceFiles { get; }

    DbSet<RightsEvaluation> RightsEvaluations { get; }

    DbSet<UsageVerdict> UsageVerdicts { get; }

    DbSet<BibliographicReference> BibliographicReferences { get; }

    DbSet<Work> Works { get; }

    DbSet<Tradition> Traditions { get; }

    DbSet<WorkTraditionAssociation> WorkTraditionAssociations { get; }

    DbSet<Collection> Collections { get; }

    DbSet<CollectionMember> CollectionMembers { get; }

    DbSet<ReferenceScheme> ReferenceSchemes { get; }

    DbSet<WorkCanonicalScheme> WorkCanonicalSchemes { get; }

    DbSet<WorkReferenceName> WorkReferenceNames { get; }

    DbSet<DatingHypothesis> DatingHypotheses { get; }

    DbSet<EditorialText> EditorialTexts { get; }

    DbSet<SegmentLocatorSet> SegmentLocatorSets { get; }

    DbSet<RevisionCharacterCount> RevisionCharacterCounts { get; }

    DbSet<SegmentLocator> SegmentLocators { get; }

    DbSet<Publication> Publications { get; }

    DbSet<PublicationDateClaim> PublicationDateClaims { get; }

    DbSet<TextVersion> TextVersions { get; }

    DbSet<TextVersionRevision> Revisions { get; }

    DbSet<Division> Divisions { get; }

    DbSet<Segment> Segments { get; }

    DbSet<ImportRun> ImportRuns { get; }

    DbSet<ImportJob> ImportJobs { get; }

    DbSet<ImportJobEvent> ImportJobEvents { get; }

    DbSet<Witness> Witnesses { get; }

    DbSet<WitnessAttestation> WitnessAttestations { get; }

    DbSet<WitnessHolding> WitnessHoldings { get; }

    DbSet<WitnessDateClaim> WitnessDateClaims { get; }

    DbSet<RevisionCoverage> RevisionCoverages { get; }

    DbSet<RevisionSearchData> RevisionSearchData { get; }

    DbSet<SegmentSearchData> SegmentSearchData { get; }

    DatabaseFacade Database { get; }

    ChangeTracker ChangeTracker { get; }

    Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
}
