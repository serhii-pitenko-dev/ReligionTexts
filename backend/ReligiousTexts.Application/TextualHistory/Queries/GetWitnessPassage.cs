using System.Globalization;
using System.Text.RegularExpressions;
using Microsoft.EntityFrameworkCore;
using ReligiousTexts.Application.Common.Exceptions;
using ReligiousTexts.Application.Common.Mediator;
using ReligiousTexts.Application.Common.Persistence;
using ReligiousTexts.Application.Contracts.TextualHistory;
using ReligiousTexts.Application.Corpus.Queries;
using ReligiousTexts.Domain.Corpus;
using ReligiousTexts.Domain.Sources;
using ReligiousTexts.Domain.TextualHistory;

namespace ReligiousTexts.Application.TextualHistory.Queries;

/// <summary>A passage of a work in its manuscript witnesses, from <paramref name="From"/> to <paramref name="To"/> inclusive.</summary>
public sealed record GetWitnessPassage(string WorkKey, string? From, string? To) : IQuery<WitnessPassageDto>;

/// <summary>
/// Reads the published transcription revisions of a work's witnesses (M08) and their attestation evidence for a passage.
/// Only transcriptions whose dataset allows <see cref="UsageType.PrivateReading"/> are shown (D-094); a denied one is left
/// out exactly like an unknown one. Rows are the loci of the passage that at least one shown witness has evidence for;
/// a witness without evidence at a row's locus has that locus outside its imported passage. Each column states the
/// witness's identity basis as recorded at registration and, from the witness's displayable records (the rule of
/// <see cref="GetWitnessRecordsHandler"/>), whether any holding or production date is recorded now (run 20261121-001).
/// Read-only.
/// </summary>
internal sealed partial class GetWitnessPassageHandler(IAppDbContext db) : IRequestHandler<GetWitnessPassage, WitnessPassageDto>
{
    public const string OutsideImportedScope = "OutsideImportedScope";

    private const int MaxLoci = 500;

    public async Task<WitnessPassageDto> Handle(GetWitnessPassage request, CancellationToken cancellationToken)
    {
        var workKey = ReadableTextVersions.ValidateKey(request.WorkKey, "work");
        var from = ParseLocus(request.From, "from");
        var to = ParseLocus(request.To, "to");
        if (from.Prefix != to.Prefix || from.SortKey > to.SortKey)
        {
            throw RequestValidationException.For("to", "The passage ends at a locus of the same book at or after its start.");
        }

        var work = await db.Works.AsNoTracking().SingleOrDefaultAsync(w => w.Key == workKey, cancellationToken)
            ?? throw new NotFoundException($"Work '{workKey}' does not exist.");

        var shown = await (
                from textVersion in db.TextVersions.AsNoTracking()
                    .Where(t => t.WorkId == work.Id && t.Kind == TextVersionKind.Transcription)
                from revision in db.Revisions.AsNoTracking()
                    .Where(r => r.Id == textVersion.CurrentRevisionId && r.Status == TextVersionRevisionStatus.Published)
                from datasetVersion in db.DatasetVersions.AsNoTracking().Where(v => v.Id == revision.DatasetVersionId)
                from dataset in db.Datasets.AsNoTracking().Where(d => d.Id == datasetVersion.DatasetId)
                from rights in db.RightsEvaluations.AsNoTracking().Where(e => e.Id == datasetVersion.RightsEvaluationId)
                from file in db.SourceFiles.AsNoTracking().Where(f => f.DatasetVersionId == datasetVersion.Id)
                from witness in db.Witnesses.AsNoTracking().Where(w => w.Id == textVersion.WitnessId)
                where db.UsageVerdicts.Any(u =>
                    u.DatasetId == dataset.Id && u.Use == ReadableTextVersions.ReadingUse && u.Outcome == UsageVerdictOutcome.Allowed)
                select new { textVersion, revision, datasetVersion, dataset, rights, file, witness })
            .ToListAsync(cancellationToken);
        shown = shown.OrderBy(s => SiglumOrder(s.witness.Siglum)).ThenBy(s => s.witness.Siglum, StringComparer.Ordinal).ToList();

        var revisionIds = shown.Select(s => s.revision.Id).ToList();
        var attestations = await db.WitnessAttestations.AsNoTracking()
            .Where(a => revisionIds.Contains(a.RevisionId) && a.WorkId == work.Id && a.SortKey >= from.SortKey && a.SortKey <= to.SortKey)
            .ToListAsync(cancellationToken);
        if (attestations.Select(a => a.SortKey).Distinct().Count() > MaxLoci)
        {
            throw RequestValidationException.For("to", $"A passage has at most {MaxLoci} loci with evidence.");
        }

        var segmentIds = attestations.Where(a => a.SegmentId is not null).Select(a => a.SegmentId!.Value).ToList();
        var segments = await db.Segments.AsNoTracking().Where(s => segmentIds.Contains(s.Id)).ToDictionaryAsync(s => s.Id, cancellationToken);
        var coverages = (await db.RevisionCoverages.AsNoTracking().Where(c => revisionIds.Contains(c.RevisionId)).ToListAsync(cancellationToken))
            .ToDictionary(c => (c.RevisionId, c.Kind));

        var witnessIds = shown.Select(s => s.witness.Id).Distinct().ToList();
        var held = (await GetWitnessRecordsHandler.DisplayableHoldings(db).Where(h => witnessIds.Contains(h.WitnessId))
            .Select(h => h.WitnessId).Distinct().ToListAsync(cancellationToken)).ToHashSet();
        var dated = (await GetWitnessRecordsHandler.DisplayableDateClaims(db).Where(c => witnessIds.Contains(c.WitnessId))
            .Select(c => c.WitnessId).Distinct().ToListAsync(cancellationToken)).ToHashSet();

        var columns = shown.Select(s => new WitnessColumnDto(
            s.witness.Key, s.witness.Siglum, s.witness.SiglumSystem, s.witness.Designation, GetWitnessRecordsHandler.IdentityBasis(s.witness),
            s.textVersion.Key, s.revision.Id, s.revision.ContentDigest!, CharacterCounting.FirstHandLayer,
            s.dataset.Key, s.dataset.Title, s.dataset.Distributor, $"{s.datasetVersion.AnchorKind}: {s.datasetVersion.AnchorValue}",
            s.rights.Licence, s.rights.TermsUrl, s.file.SourceUrl, s.file.Sha256,
            coverages.GetValueOrDefault((s.revision.Id, CoverageKind.SourceFile))?.Summary ?? "Not recorded.",
            coverages.GetValueOrDefault((s.revision.Id, CoverageKind.Imported))?.Summary ?? "Not recorded.",
            "NotRecorded", !held.Contains(s.witness.Id), !dated.Contains(s.witness.Id), s.textVersion.Language.Value)).ToList();

        var byLocus = attestations.GroupBy(a => (a.SortKey, a.Locus)).OrderBy(g => g.Key.SortKey).ToList();
        var rows = new List<WitnessPassageRowDto>(byLocus.Count);
        foreach (var locus in byLocus)
        {
            var cells = new List<WitnessCellDto>(shown.Count);
            foreach (var s in shown)
            {
                var attestation = locus.SingleOrDefault(a => a.RevisionId == s.revision.Id);
                if (attestation is null)
                {
                    cells.Add(new WitnessCellDto(s.witness.Key, OutsideImportedScope, null, null, null, null, null, null, null, [],
                        new Dictionary<string, int>(), null));
                    continue;
                }

                var segment = attestation.SegmentId is { } id ? segments[id] : null;
                var markup = segment?.Markup;
                cells.Add(new WitnessCellDto(
                    s.witness.Key, attestation.Status.ToString(), attestation.EvidenceKind.ToString(), attestation.ReviewState,
                    $"{attestation.Rule} {attestation.RuleVersion}", attestation.SourceCode, attestation.SourceLocator,
                    segment?.Text,
                    markup is not null && markup.FinalLayerText != segment!.Text ? markup.FinalLayerText : null,
                    markup is null ? [] : Corrections(markup.Nodes),
                    markup is null ? new Dictionary<string, int>() : Signs(markup.Nodes),
                    markup is null ? null : Nodes(markup.Nodes)));
            }

            rows.Add(new WitnessPassageRowDto(locus.Key.Locus, cells));
        }

        List<string> notes =
        [
            "Each cell states what one witness's transcription shows at one locus, by the named rule; it is not a judgement about the original text.",
            "Text is the first-hand reading as stored; supplied letters and words are not witness text and are left out of it.",
            "Extant coverage of the manuscripts is not recorded: a locus without evidence is outside the imported passage, not evidence of absence.",
            "A witness's identity basis is the text recorded when the witness was registered and is never updated; holdingsUnknown and undated state whether sourced holdings and production dates are recorded now, and /api/witnesses/{key} serves them.",
            "Loci that no shown witness has evidence for are not listed.",
        ];
        return new WitnessPassageDto(work.Key, from.Text, to.Text, columns, rows, notes);
    }

    private static (string Prefix, long SortKey, string Text) ParseLocus(string? value, string name)
    {
        if (value is null || LocusPattern().Match(value) is not { Success: true } match)
        {
            throw RequestValidationException.For(name, "A locus is {Book}.{chapter}.{verse}, for example John.7.52.");
        }

        var chapter = long.Parse(match.Groups[2].Value, NumberStyles.None, CultureInfo.InvariantCulture);
        var verse = long.Parse(match.Groups[3].Value, NumberStyles.None, CultureInfo.InvariantCulture);
        return (match.Groups[1].Value, chapter * 1_000_000 + verse * 1_000, value);
    }

    // Gregory–Aland order: papyri (P) first, then the numbered majuscules, each by number.
    internal static (int, int) SiglumOrder(string siglum) =>
        siglum.StartsWith('P') && int.TryParse(siglum.AsSpan(1), NumberStyles.None, CultureInfo.InvariantCulture, out var papyrus) ? (0, papyrus)
        : int.TryParse(siglum, NumberStyles.None, CultureInfo.InvariantCulture, out var number) ? (1, number)
        : (2, 0);

    private static List<WitnessCorrectionDto> Corrections(IReadOnlyList<MarkupNode> nodes) =>
        nodes.OfType<MarkupCorrection>()
            .Select(c => new WitnessCorrectionDto(c.Readings.Select(r => new WitnessReadingDto(r.Hand, PlainText(r.Nodes))).ToList()))
            .ToList();

    private static string PlainText(IReadOnlyList<MarkupNode> nodes) => string.Concat(nodes.Select(n => n switch
    {
        MarkupText text => text.Value,
        MarkupUnclear unclear => PlainText(unclear.Nodes),
        MarkupAbbreviation abbreviation => PlainText(abbreviation.Nodes),
        _ => "",
    }));

    // Counts of the transcription signs in a segment, by node type and code, including those inside corrections.
    private static Dictionary<string, int> Signs(IReadOnlyList<MarkupNode> nodes)
    {
        var signs = new SortedDictionary<string, int>(StringComparer.Ordinal);
        void Count(IReadOnlyList<MarkupNode> list)
        {
            foreach (var node in list)
            {
                var (name, children) = node switch
                {
                    MarkupBreak b => ($"break:{b.Kind}", null),
                    MarkupGap g => ($"gap:{g.Kind}", null),
                    MarkupUnclear u => ("damaged", u.Nodes),
                    MarkupSupplied s => ($"supplied:{s.Code}{(s.WordAttribute is null ? "" : $"({s.WordAttribute})")}", s.Nodes),
                    MarkupAbbreviation a => ($"abbreviation:{a.Code}", a.Nodes),
                    MarkupCorrection => ("correction", null),
                    MarkupAltVerse => ("alternate-verse", null),
                    MarkupVerseStatus v => ($"verse:{v.Code}", null),
                    _ => ((string?)null, (IReadOnlyList<MarkupNode>?)null),
                };
                if (name is not null)
                {
                    signs[name] = signs.GetValueOrDefault(name) + 1;
                }

                if (children is not null)
                {
                    Count(children);
                }

                if (node is MarkupCorrection correction)
                {
                    foreach (var reading in correction.Readings)
                    {
                        Count(reading.Nodes);
                    }
                }
            }
        }

        Count(nodes);
        return new Dictionary<string, int>(signs);
    }

    private static List<WitnessMarkupNodeDto> Nodes(IReadOnlyList<MarkupNode> nodes) => nodes.Select(n => n switch
    {
        MarkupText t => new WitnessMarkupNodeDto("text", Value: t.Value),
        MarkupBreak b => new WitnessMarkupNodeDto("break", Kind: b.Kind, Skip: b.Skip),
        MarkupGap g => new WitnessMarkupNodeDto("gap", Kind: g.Kind),
        MarkupUnclear u => new WitnessMarkupNodeDto("damaged", Nodes: Nodes(u.Nodes)),
        MarkupSupplied s => new WitnessMarkupNodeDto("supplied", Code: s.Code, WordAttribute: s.WordAttribute, Nodes: Nodes(s.Nodes)),
        MarkupAbbreviation a => new WitnessMarkupNodeDto("abbreviation", Code: a.Code, Nodes: Nodes(a.Nodes)),
        MarkupCorrection c => new WitnessMarkupNodeDto("correction",
            Readings: c.Readings.Select(r => new WitnessMarkupReadingDto(r.Hand, Nodes(r.Nodes))).ToList()),
        MarkupAltVerse v => new WitnessMarkupNodeDto("alternate-verse", Value: v.Number),
        MarkupVerseStatus v => new WitnessMarkupNodeDto("verse-status", Code: v.Code),
        _ => throw new InvalidOperationException($"A transcription segment has an unexpected {n.GetType().Name} node."),
    }).ToList();

    [GeneratedRegex(@"^([A-Za-z0-9]{1,32})\.([1-9][0-9]{0,5})\.([1-9][0-9]{0,2})$", RegexOptions.CultureInvariant, matchTimeoutMilliseconds: 1000)]
    private static partial Regex LocusPattern();
}
