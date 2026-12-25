using System.Globalization;
using System.Text.Json;
using ReligiousTexts.Application.Common.Exceptions;
using ReligiousTexts.Application.Sources.Curation;
using ReligiousTexts.Domain.Corpus;
using ReligiousTexts.Domain.TextualHistory;

namespace ReligiousTexts.Application.Ingestion;

/// <summary>
/// The import rules for witness transcriptions (M08, IMP-11): the curated passage, how the source is read, how the parsed
/// passage is validated, and how its attestation evidence and coverage are derived. Nothing here guesses: a locus the
/// source has no line for is reported as such, never filled from another version.
/// </summary>
internal static class Transcriptions
{
    /// <summary>The attestation rule of <see cref="Attest"/> and its version.</summary>
    public const string AttestationRule = "cntr-mes-verse";

    public const int AttestationRuleVersion = 1;

    public const string TextCode = ParsedLocus.TextCode;

    public const string NoLineCode = ParsedLocus.NoLineCode;

    /// <summary>The only verse status a v1 import accepts inside its passage: the whole verse absent (CNTR <c>-</c>).</summary>
    public const string AbsentCode = "-";

    private static readonly JsonSerializerOptions Json = new(JsonSerializerDefaults.Web);

    /// <summary>
    /// Parses the curated passage: entries <c>{chapter}.{first}-{last}</c> or <c>{chapter}.{verse}</c>, numbers from 1 without
    /// leading zeros, in reading order without overlaps.
    /// </summary>
    public static IReadOnlyList<PassageRange> ParsePassage(CuratedImportProfile profile)
    {
        var transcription = profile.Transcription
            ?? throw new DomainRuleException($"Import profile '{profile.Key}' is not a transcription profile.");
        if (transcription.Passage is not { Count: > 0 })
        {
            throw new DomainRuleException($"Import profile '{profile.Key}' names no passage.");
        }

        var ranges = new List<PassageRange>();
        foreach (var entry in transcription.Passage)
        {
            var parts = (entry ?? "").Split('.');
            var verses = parts.Length == 2 ? parts[1].Split('-') : [];
            if (parts.Length != 2 || !TryNumber(parts[0], out var chapter) || verses.Length is not (1 or 2)
                || !TryNumber(verses[0], out var first) || !TryNumber(verses[^1], out var last) || (verses.Length == 2 && last <= first))
            {
                throw new DomainRuleException($"Import profile '{profile.Key}': the passage entry '{entry}' is not chapter.verse or chapter.first-last.");
            }

            if (ranges.Count > 0 && (chapter < ranges[^1].Chapter || (chapter == ranges[^1].Chapter && first <= ranges[^1].LastVerse)))
            {
                throw new DomainRuleException($"Import profile '{profile.Key}': the passage entry '{entry}' is not after the previous one.");
            }

            ranges.Add(new PassageRange(chapter, first, last));
        }

        return ranges;
    }

    /// <summary>Every locus of the passage as (chapter, verse), in order.</summary>
    public static IEnumerable<(int Chapter, int Verse)> Loci(IReadOnlyList<PassageRange> passage) =>
        passage.SelectMany(r => Enumerable.Range(r.FirstVerse, r.LastVerse - r.FirstVerse + 1).Select(v => (r.Chapter, v)));

    /// <summary>Reads the profile's book, or for a transcription profile its passage, from the source.</summary>
    public static ParsedBook Read(IUsfxSourceAdapter adapter, Stream stream, CuratedImportProfile profile)
    {
        if (profile.Transcription is null)
        {
            return adapter.ReadBook(stream, profile.BookCode, profile.AdapterVersion!);
        }

        if (adapter is not ITranscriptionSourceAdapter transcriptionAdapter)
        {
            throw new DomainRuleException($"Profile '{profile.Key}' is a transcription profile, but adapter '{adapter.AdapterId}' does not read transcriptions.");
        }

        return transcriptionAdapter.ReadPassage(stream, profile.BookCode, profile.AdapterVersion!, ParsePassage(profile));
    }

    /// <summary>
    /// The import rules for a transcription passage: no book title (the source has none); chapters and verses in passage
    /// order, each inside the passage and at most once; the source locator <c>BBCCCVVV</c> of its book, chapter and verse;
    /// text (or, for a verse the original scribe wrote in as a correction, an empty first-hand text with the correction's
    /// readings), or for a line without words exactly one verse status node and no text; no U+0000; the adapter's loci are
    /// exactly the passage's, and each locus with a line has its segment. Anything else is reported, never repaired.
    /// </summary>
    public static void Validate(ParsedBook book, CuratedImportProfile profile)
    {
        var findings = new List<string>();
        var passage = ParsePassage(profile);
        if (book.Title is not null)
        {
            findings.Add($"The source gives a book title '{book.Title}'; a transcription passage has none.");
        }

        if (book.Transcription is not { } transcription)
        {
            throw new SourceFormatException(["The adapter returned no transcription facts for the passage."]);
        }

        var expected = Loci(passage).ToList();
        var loci = transcription.Loci;
        if (loci.Count != expected.Count || loci.Select(l => (l.Chapter, l.Verse)).Where((l, i) => l != expected[i]).Any())
        {
            findings.Add($"The adapter reports {loci.Count} loci, not the passage's {expected.Count} in order.");
        }

        var segments = new Dictionary<(int, int), ParsedVerse>();
        (int Chapter, int Verse) previous = (0, 0);
        foreach (var chapter in book.Chapters)
        {
            if (!TryNumber(chapter.Label, out var chapterNumber) || !passage.Any(r => r.Chapter == chapterNumber))
            {
                findings.Add($"Line {chapter.Line}: chapter '{chapter.Label}' is not a chapter of the passage.");
                continue;
            }

            foreach (var verse in chapter.Verses)
            {
                if (!TryNumber(verse.Label, out var verseNumber)
                    || !passage.Any(r => r.Chapter == chapterNumber && verseNumber >= r.FirstVerse && verseNumber <= r.LastVerse))
                {
                    findings.Add($"Line {verse.Line}: verse '{chapter.Label}.{verse.Label}' is not in the passage.");
                    continue;
                }

                if ((chapterNumber, verseNumber).CompareTo(previous) <= 0)
                {
                    findings.Add($"Line {verse.Line}: verse '{chapter.Label}.{verse.Label}' is not after the previous verse; each locus is imported once, in order.");
                }

                previous = (chapterNumber, verseNumber);
                var locator = $"{book.BookCode}{chapterNumber:D3}{verseNumber:D3}";
                if (verse.SourceLocator != locator)
                {
                    findings.Add($"Line {verse.Line}: the source locator '{verse.SourceLocator}' is not {locator}.");
                }

                var status = verse.Markup?.Nodes is [MarkupVerseStatus only] ? only.Code : null;
                // A verse the original scribe first left out and then wrote in as a correction (CNTR x{} {…}, Technical
                // Reference §1.2.1.7) has an empty first-hand reading; its words are in the original scribe's corrected
                // reading, kept with every hand. It is not a line without text (run 20261120-002: P66 John 17:16, 01 John
                // 19:20 and 21:25). Text only in a later hand's reading is not the original scribe's (later correctors are
                // separate witnesses, Technical Reference §1.1.2) and is refused, as is any other line without text.
                var writtenInByScribe = status is null && verse.Text.Length == 0
                    && verse.Markup?.Nodes.OfType<MarkupCorrection>().Any(c => c.Readings.Any(r =>
                        r.Hand == SegmentMarkup.OriginalScribeHand && SegmentMarkup.TextOf(r.Nodes).Length > 0)) == true;
                if (status is null ? string.IsNullOrEmpty(verse.Text) && !writtenInByScribe : verse.Text.Length > 0)
                {
                    var onlyLater = status is null && verse.Markup is { } m && m.FinalLayerText.Length > 0;
                    findings.Add($"Line {verse.Line}: verse {verse.SourceLocator} has " + (status is not null ? "text beside its verse status."
                        : onlyLater ? "text only in a later hand's correction, none of the original scribe; not supported." : "no text."));
                }

                if (verse.Text.Contains('\0'))
                {
                    findings.Add($"Line {verse.Line}: verse {verse.SourceLocator} contains U+0000, which PostgreSQL cannot store.");
                }

                segments[(chapterNumber, verseNumber)] = verse;
            }
        }

        foreach (var locus in loci)
        {
            var hasSegment = segments.TryGetValue((locus.Chapter, locus.Verse), out var verse);
            if (locus.SourceCode == NoLineCode ? hasSegment : !hasSegment || verse!.SourceLocator != locus.SourceLocator)
            {
                findings.Add($"Locus {locus.Chapter}.{locus.Verse}: the adapter's source code '{locus.SourceCode}' disagrees with the parsed verses.");
            }
            else if (locus.SourceCode is not (TextCode or NoLineCode or AbsentCode))
            {
                findings.Add($"Locus {locus.Chapter}.{locus.Verse}: the source code '{locus.SourceCode}' has no attestation rule in version {AttestationRuleVersion}.");
            }
        }

        // A revision holds segments: a source with no line in the whole passage gives nothing to store, and its loci would
        // all be "no line" (insufficient evidence), which says nothing about the manuscript. Refused, never filled.
        if (segments.Count == 0)
        {
            findings.Add($"The source has no line in the passage {profile.SegmentKeyPrefix} {string.Join(", ", profile.Transcription!.Passage)}; " +
                "version 1 imports a passage only where the transcription has at least one line in it.");
        }

        if (profile.ExpectedCoverage.Chapters is { } chapters && chapters != book.Chapters.Count)
        {
            findings.Add($"The passage has lines in {book.Chapters.Count} chapters; the curated profile expects {chapters}.");
        }

        if (profile.ExpectedCoverage.Verses is { } expectedVerses && expectedVerses != segments.Count)
        {
            findings.Add($"The source has {segments.Count} lines in the passage; the curated profile expects {expectedVerses}.");
        }

        if (findings.Count > 0)
        {
            throw new SourceFormatException(findings);
        }
    }

    /// <summary>
    /// The attestation rule <c>cntr-mes-verse</c> version 1: what the source has at a locus, as one of the five statuses of
    /// D-063, with the evidence kind and the basis in words. It states what the transcription shows, nothing more.
    /// </summary>
    public static (AttestationStatus Status, EvidenceKind Kind, string Basis) Attest(string sourceCode) => sourceCode switch
    {
        TextCode => (AttestationStatus.PresentInSurvivingText, EvidenceKind.Observation,
            "The transcription has a line for this verse with at least one letter on the manuscript, not supplied (CNTR Technical " +
            "Reference §1.2.1: Class 1 transcriptions cover all verses contained on a manuscript; a verse is included only where " +
            "at least one character is present)."),
        AbsentCode => (AttestationStatus.AbsentWhereCorrespondingTextSurvives, EvidenceKind.Observation,
            "The transcription codes the whole verse as absent: '-' without words (CNTR Technical Reference §1.2.1.6: '+' or '-' " +
            "without an accompanying word indicates that an entire verse was present or absent; without '~' it is not by vid). " +
            "Recorded as the source states it; it says nothing about how or why the verse is absent."),
        NoLineCode => (AttestationStatus.InsufficientEvidence, EvidenceKind.Observation,
            "The transcription has no line for this verse. A Class 1 transcription omits a verse with no surviving character, so " +
            "this is not evidence of absence; without a sourced record of the manuscript's extant coverage, physical loss and " +
            "absence cannot be told apart."),
        _ => throw new DomainRuleException($"The source code '{sourceCode}' has no attestation rule in version {AttestationRuleVersion}."),
    };

    /// <summary>The imported coverage of a parsed passage: its loci, and what the source has there.</summary>
    public static (string Summary, string Json) ImportedCoverage(CuratedImportProfile profile, ParsedTranscription transcription)
    {
        var loci = transcription.Loci;
        var byCode = loci.GroupBy(l => l.SourceCode).ToDictionary(g => g.Key, g => g.Count(), StringComparer.Ordinal);
        var withLine = loci.Where(l => l.Line is not null).ToList();
        var summary = $"Passage {profile.SegmentKeyPrefix} {string.Join(", ", profile.Transcription!.Passage)}: {loci.Count} loci; " +
            $"{byCode.GetValueOrDefault(TextCode)} with text, {byCode.GetValueOrDefault(AbsentCode)} coded absent ('-'), " +
            $"{byCode.GetValueOrDefault(NoLineCode)} without a line.";
        var json = JsonSerializer.Serialize(new
        {
            passage = profile.Transcription.Passage,
            passageBasis = profile.Transcription.PassageBasis,
            loci = loci.Count,
            segments = withLine.Count,
            sourceCodes = byCode.OrderBy(p => p.Key, StringComparer.Ordinal).ToDictionary(p => p.Key, p => p.Value),
            noLine = loci.Where(l => l.SourceCode == NoLineCode).Select(l => $"{profile.SegmentKeyPrefix}.{l.Chapter}.{l.Verse}").ToList(),
            firstLine = withLine.Count > 0 ? withLine.Min(l => l.Line) : null,
            lastLine = withLine.Count > 0 ? withLine.Max(l => l.Line) : null,
        }, Json);
        return (summary, json);
    }

    /// <summary>The sort key of a locus, as the locator methods give it (chapter × 1,000,000 + verse × 1,000).</summary>
    public static long SortKey(int chapter, int verse) => chapter * 1_000_000L + verse * 1_000L;

    private static bool TryNumber(string? text, out int number)
    {
        number = 0;
        return text is { Length: > 0 and <= 6 } && text[0] != '0' && text.All(char.IsAsciiDigit)
            && int.TryParse(text, NumberStyles.None, CultureInfo.InvariantCulture, out number);
    }
}
