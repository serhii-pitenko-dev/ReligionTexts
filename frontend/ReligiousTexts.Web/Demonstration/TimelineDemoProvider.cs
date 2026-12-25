using System.Globalization;

namespace ReligiousTexts.Web.Demonstration;

/// <summary>
/// HGV's dating of the papyrus P.Cair. Zen. 3 59450, as its record 1089 states it: the phrase, the attribute values
/// exactly as written, and the basis. Nothing is derived here but the year numbers of <see cref="HgvYear"/>.
/// </summary>
public sealed record HgvDating(string Phrase, string NotBefore, string NotAfter, string Precision, string Basis)
{
    public HgvYear Earliest => HgvYear.Parse(NotBefore);

    public HgvYear Latest => HgvYear.Parse(NotAfter);
}

/// <summary>
/// One year as HGV writes it in <c>notBefore</c> and <c>notAfter</c>: TEI <c>att.datable.w3c</c>, which follows W3C XML
/// Schema Part 2, Second Edition (2004). That numbering has no year 0, and "-0001" is 1 BCE, so "-0275" is 275 BCE (TEI P5
/// 4.12.0, XML Schema 1.0 §3.2.7, EpiDoc Guidelines 9.8 "Date of origin"; docs/demo-samples/timeline/MANIFEST.md §2).
/// XML Schema 1.1 reads the same digits one year earlier, so this record must not go through a 1.1 parser.
/// </summary>
public readonly record struct HgvYear(int Signed)
{
    public static HgvYear Parse(string value)
    {
        var signed = int.Parse(value, NumberStyles.AllowLeadingSign, CultureInfo.InvariantCulture);
        if (signed == 0)
        {
            throw new FormatException($"'{value}' is not a year: this numbering has no year 0.");
        }

        return new HgvYear(signed);
    }

    /// <summary>The year whose astronomical number is given: 0 is 1 BCE, -274 is 275 BCE.</summary>
    public static HgvYear FromAstronomical(int astronomical) => new(astronomical <= 0 ? astronomical - 1 : astronomical);

    public bool IsBce => Signed < 0;

    /// <summary>The year's number with its era: 275 for 275 BCE, 14 for 14 CE.</summary>
    public int EraYear => Math.Abs(Signed);

    /// <summary>The astronomical year of DOMAIN_MODEL §6.10, which counts 1 BCE as 0: 275 BCE is -274.</summary>
    public int Astronomical => IsBce ? Signed + 1 : Signed;
}

/// <summary>
/// The isolated provider of the timeline demonstration (INT-03, TL-02, TL-03, TL-04, TL-07; UI_UX_GUIDELINES §10). It
/// holds one static record: HGV's dating of the papyrus P.Cair. Zen. 3 59450, copied verbatim from the pinned HGV record
/// 1089 (idp.data commit d9387868, FragmentaryDemoSampleProvider.HgvRecordUrl; the same bytes are kept in
/// docs/demo-samples/witness-attestation/source/hgv-1089.xml). The papyrus is a documentary letter that is not assigned to a
/// tradition in this library, so the record never reaches a tradition page. It never calls the API, and nothing in the
/// catalogue, the database or the reader uses it. Source, convention and mapping: docs/demo-samples/timeline/MANIFEST.md.
/// </summary>
public sealed class TimelineDemoProvider
{
    /// <summary>The papyrus as HGV designates it: its principal edition, series "P.Cair. Zen.", volume 3, number 59450.</summary>
    public const string Designation = "P.Cair. Zen. 3 59450";

    /// <summary>The record's <c>origDate</c>: <c>notBefore="-0275" notAfter="-0226" precision="low"</c>, "Mitte III v.Chr."</summary>
    public HgvDating Dating { get; } = new(HgvWitnessRecord.Date, "-0275", "-0226", "low", HgvWitnessRecord.DateBasis);

    /// <summary>
    /// The axis window [R]: a linear scale from the start of 325 BCE to the end of 176 BCE, 50 years either side of the
    /// recorded bounds, with a tick at the start of every 25th year. It is a display choice, not a claim about the papyrus.
    /// </summary>
    public HgvYear WindowStart { get; } = new(-325);

    public HgvYear WindowEnd { get; } = new(-176);

    public int TickStep { get; } = 25;

    /// <summary>
    /// The year that starts where the window ends: the end of 176 BCE is the start of 175 BCE, the last tick. The page names
    /// the window by the starts of 325 and 175 BCE, as its edge ticks are labelled.
    /// </summary>
    public HgvYear WindowEdge => HgvYear.FromAstronomical(WindowEnd.Astronomical + 1);

    /// <summary>The window's length in years, both end years included: 150.</summary>
    public int WindowYears => WindowEnd.Astronomical + 1 - WindowStart.Astronomical;

    /// <summary>The ticks, each at the start of its year, from the window's start to its end boundary.</summary>
    public IReadOnlyList<HgvYear> Ticks
    {
        get
        {
            var ticks = new List<HgvYear>();
            for (var astronomical = WindowStart.Astronomical; astronomical <= WindowEnd.Astronomical + 1; astronomical += TickStep)
            {
                ticks.Add(HgvYear.FromAstronomical(astronomical));
            }

            return ticks;
        }
    }

    /// <summary>
    /// Where the start of a year lies across the window, from 0 to 100. Positions are on the astronomical scale, so the
    /// distance between two BCE years is their difference with no gap for a year 0.
    /// </summary>
    public double StartOf(HgvYear year) => 100.0 * (year.Astronomical - WindowStart.Astronomical) / WindowYears;

    /// <summary>Where the end of a year, the start of the next, lies across the window.</summary>
    public double EndOf(HgvYear year) => 100.0 * (year.Astronomical + 1 - WindowStart.Astronomical) / WindowYears;
}
