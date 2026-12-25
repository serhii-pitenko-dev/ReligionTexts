using ReligiousTexts.Domain.Common;
using ReligiousTexts.Domain.Corpus;
using ReligiousTexts.Domain.Library;

namespace ReligiousTexts.UnitTests.Corpus;

/// <summary>
/// Which address a segment gets, and that anything unclear refuses the whole mapping instead of being guessed. The book
/// "Test" with the codes TST and 99 is a placeholder.
/// </summary>
[TestClass]
public sealed class SegmentLocatorMappingTests
{
    private static readonly ReferenceScheme Verses = Scheme(LocusSyntax.BookChapterVerse, "book", "chapter", "verse");
    private static readonly ReferenceScheme Numbers = Scheme(LocusSyntax.Number, "number");

    [TestMethod]
    public void UsfxVersesAreOrderedByNumberNotByText()
    {
        var mapping = Usfx(Verse(1, "10", "1"), Verse(2, "2", "10"), Verse(3, "2", "9"));

        Assert.IsEmpty(mapping.Problems);
        CollectionAssert.AreEqual(
            new[] { "Test.2.9", "Test.2.10", "Test.10.1" }, mapping.Locators.Select(l => l.LocusPath).ToArray());
        CollectionAssert.AreEqual(new[] { 3L, 2L, 1L }, mapping.Locators.Select(l => l.SegmentId).ToArray());
    }

    [TestMethod]
    public void SourceLocatorIsKeptAsTheSourceWroteIt()
    {
        var locator = Mes(Verse(1, "3", "16") with { SourceLocator = "99003016" }).Locators.Single();

        Assert.AreEqual("99003016", locator.LocatorVerbatim);
        Assert.AreEqual("Test.3.16", locator.LocusPath);
    }

    [TestMethod]
    public void UsfxAndMesPutTheSameVerseAtTheSamePlace()
    {
        var usfx = Usfx(Verse(1, "3", "16")).Locators.Single();
        var mes = Mes(Verse(1, "3", "16") with { SourceLocator = "99003016" }).Locators.Single();

        Assert.AreEqual(usfx.LocusPath, mes.LocusPath);
        Assert.AreEqual(usfx.SortKey, mes.SortKey);
    }

    [TestMethod]
    [DataRow(null, DisplayName = "no source locator")]
    [DataRow("TST.3", DisplayName = "no verse")]
    [DataRow("TST.3.16a", DisplayName = "part of a verse")]
    [DataRow("TST.03.16", DisplayName = "leading zero")]
    [DataRow("TST.3.0", DisplayName = "verse zero")]
    [DataRow("tst.3.16", DisplayName = "lower-case book")]
    [DataRow("OTH.3.16", DisplayName = "another book")]
    [DataRow("TST.4.16", DisplayName = "another chapter than the label")]
    [DataRow("TST.3.17", DisplayName = "another verse than the label")]
    public void UnclearUsfxLocatorRefusesTheWholeMapping(string? sourceLocator)
    {
        var mapping = Usfx(Verse(1, "3", "15"), Verse(2, "3", "16") with { SourceLocator = sourceLocator });

        AssertRefused(mapping, "segment Test.3.16");
    }

    [TestMethod]
    public void VerseThatWouldRunIntoTheNextChapterIsRefused()
    {
        Assert.IsEmpty(Usfx(Verse(1, "3", "999")).Problems);
        AssertRefused(Usfx(Verse(1, "3", "1000")), "out of range");
    }

    [TestMethod]
    [DataRow("9903016", DisplayName = "seven digits")]
    [DataRow("99003000", DisplayName = "verse zero")]
    [DataRow("98003016", DisplayName = "another book")]
    [DataRow("99016003", DisplayName = "chapter and verse exchanged")]
    public void UnclearMesReferenceRefusesTheWholeMapping(string sourceLocator)
    {
        var mapping = Mes(Verse(1, "3", "16") with { SourceLocator = sourceLocator });

        AssertRefused(mapping, "segment Test.3.16");
    }

    [TestMethod]
    public void OneVerseCannotHaveTwoSegments()
    {
        AssertRefused(Usfx(Verse(1, "3", "16"), Verse(2, "3", "16")), "Test.3.16 is given to 2 segments");
    }

    [TestMethod]
    public void SegmentOfSeveralNumbersStandsAtEachOfThem()
    {
        var mapping = Numbered("1", "2-4", "7");

        Assert.IsEmpty(mapping.Problems);
        CollectionAssert.AreEqual(
            new[] { (1L, "1"), (2L, "2"), (2L, "3"), (2L, "4"), (3L, "7") },
            mapping.Locators.Select(l => (l.SegmentId, l.LocusPath)).ToArray());
    }

    [TestMethod]
    [DataRow("1-3", "3", DisplayName = "a number twice")]
    [DataRow("5", "4", DisplayName = "falling numbers")]
    [DataRow("1", "4-4", DisplayName = "a range of one number")]
    [DataRow("1", "5-3", DisplayName = "a falling range")]
    [DataRow("1", "02", DisplayName = "leading zero")]
    [DataRow("1", "2a", DisplayName = "not a number")]
    public void UnclearNumberingRefusesTheWholeMapping(string first, string second)
    {
        AssertRefused(Numbered(first, second), "segment s2");
    }

    [TestMethod]
    public void SchemeMustHaveTheFormOfTheLoci()
    {
        AssertRefused(SegmentLocatorMapping.UsfxBcv(1, Numbers, "Test", "TST", [Verse(1, "3", "16")]), "has the syntax Number");
        AssertRefused(
            SegmentLocatorMapping.VerseNumber(1, Verses, [new LocatorSource(1, "s1", 1, null, "1", "n1")]),
            "has the syntax BookChapterVerse");
    }

    [TestMethod]
    public void UnknownRuleVersionIsRefused()
    {
        AssertRefused(SegmentLocatorMapping.UsfxBcv(2, Verses, "Test", "TST", [Verse(1, "3", "16")]), "no rule version 2");
    }

    /// <summary>
    /// Stored digests are compared with new ones, so the documented listing must never change. The expected value was
    /// computed outside the program, with sha256sum over the two lines.
    /// </summary>
    [TestMethod]
    public void DigestIsTheHashOfTheDocumentedListing()
    {
        var mapping = Usfx(Verse(1, "2", "10"), Verse(2, "2", "9"));

        Assert.AreEqual("4585beb32c9d98a292bbadbd84b4c22677d79a71552c064109328982eaacaf0f", mapping.Digest);
    }

    private static void AssertRefused(SegmentLocatorMapping mapping, string problem)
    {
        Assert.IsEmpty(mapping.Locators);
        Assert.AreEqual("", mapping.Digest);
        Assert.Contains(problem, string.Join('\n', mapping.Problems));
    }

    private static SegmentLocatorMapping Usfx(params LocatorSource[] segments) =>
        SegmentLocatorMapping.UsfxBcv(1, Verses, "Test", "TST", segments);

    private static SegmentLocatorMapping Mes(params LocatorSource[] segments) =>
        SegmentLocatorMapping.MesReference(1, Verses, "Test", "99", segments);

    private static SegmentLocatorMapping Numbered(params string[] labels) =>
        SegmentLocatorMapping.VerseNumber(
            1, Numbers, [.. labels.Select((label, i) => new LocatorSource(i + 1, $"s{i + 1}", i + 1, null, label, $"n{label}"))]);

    private static LocatorSource Verse(int id, string chapter, string verse) =>
        new(id, $"Test.{chapter}.{verse}", id, chapter, verse, $"TST.{chapter}.{verse}");

    private static ReferenceScheme Scheme(LocusSyntax syntax, params string[] levels) => ReferenceScheme.Create(
        "test-scheme",
        syntax,
        levels.Select(level => (level, (IEnumerable<LocalizedText>)
            [new LocalizedText(LanguageTag.Parse("en"), level, LocalizedTextOrigin.Editorial)])),
        "TEST-DECISION",
        new DateTimeOffset(2026, 1, 1, 0, 0, 0, TimeSpan.Zero));
}
