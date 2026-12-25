namespace ReligiousTexts.Domain.Common;

/// <summary>
/// A historical date as a source states it (DOMAIN_MODEL §5.1, §6.10; R-07, R-30; DATA-12): its kind, its earliest and
/// latest years as <b>astronomical</b> year numbers, the precision of those years, a circa flag and the source's own
/// expression, kept verbatim. It is never a <see cref="DateTime"/>.
/// </summary>
/// <remarks>
/// <para>
/// <b>Astronomical years.</b> Year 1 CE = 1, 1 BCE = 0, 2 BCE = −1, 100 BCE = −99 (<see cref="HistoricalYears"/>). There is
/// a year 0 in storage but none in display: BCE/CE display converts with <see cref="HistoricalYears.ToEra"/>, which never
/// yields year 0. Years are taken as the source gives them; no conversion from another calendar (Buddhist Era, regnal
/// years, AH, …) is inferred: such a date keeps its expression, and its years are recorded only when the source itself
/// states the CE/BCE equivalent.
/// </para>
/// <para>
/// <b>Kinds and bounds.</b>
/// <list type="bullet">
/// <item><see cref="HistoricalDateKind.Point"/>: one time unit of the stated precision. Both bounds are set; at year
/// precision they are equal, otherwise they span exactly one decade (10 years), century (100) or millennium (1000).
/// Either common convention for a century is accepted (200–299 as INTF writes "III", or 201–300); the bounds keep the
/// source's.</item>
/// <item><see cref="HistoricalDateKind.Range"/>: from one unit to a later one. Both bounds are set and the earliest is
/// before the latest (a one-year "range" is a point); at decade, century or millennium precision the span is a whole
/// number of units, at least two.</item>
/// <item><see cref="HistoricalDateKind.TerminusPostQuem"/> ("after", "not before"): only the earliest bound is set; the
/// latest end is open (null).</item>
/// <item><see cref="HistoricalDateKind.TerminusAnteQuem"/> ("before", "by"): only the latest bound is set; the earliest
/// end is open (null).</item>
/// <item><see cref="HistoricalDateKind.Unknown"/>: the source says the date is not known or not stated. No bound, no
/// precision and no circa flag.</item>
/// </list>
/// A terminus bound is the year the source names. Whether the source means it inclusively ("by 70") or exclusively
/// ("before 70") stays in the expression; no year is added or subtracted.
/// </para>
/// <para>
/// <b>No manufactured precision.</b> The precision is that of the source's statement. An expression such as "late 4th
/// century" is recorded at century precision (the whole century), never turned into a numerical year range that the
/// source does not give. The expression is kept exactly (no trimming inside, no Unicode normalization).
/// </para>
/// </remarks>
public sealed class HistoricalDate
{
    /// <summary>The smallest stored astronomical year (10000 BCE). An implementation bound of M07-E against typing errors.</summary>
    public const int MinYear = -9999;

    /// <summary>The largest stored astronomical year (9999 CE). An implementation bound of M07-E against typing errors.</summary>
    public const int MaxYear = 9999;

    // EF Core materializes through this constructor; Create sets every property.
    private HistoricalDate()
    {
    }

    public HistoricalDateKind Kind { get; private set; }

    /// <summary>The earliest astronomical year, or null for an open start (terminus ante quem) or an unknown date.</summary>
    public int? EarliestYear { get; private set; }

    /// <summary>The latest astronomical year, or null for an open end (terminus post quem) or an unknown date.</summary>
    public int? LatestYear { get; private set; }

    /// <summary>The precision of the stated years; null only for an unknown date.</summary>
    public DatePrecision? Precision { get; private set; }

    /// <summary>The source qualifies the date as approximate ("c.", "about", "circa").</summary>
    public bool Circa { get; private set; }

    /// <summary>The date exactly as the source expresses it, such as <c>III (A)</c>, <c>about 90–100 CE</c> or <c>BE 2537–2542</c>.</summary>
    public string SourceExpression { get; private set; } = null!;

    /// <exception cref="DomainInvariantException">The combination of values is not a valid date of its kind.</exception>
    public static HistoricalDate Create(
        HistoricalDateKind kind, int? earliestYear, int? latestYear, DatePrecision? precision, bool circa, string sourceExpression)
    {
        ArgumentNullException.ThrowIfNull(sourceExpression);

        var expression = sourceExpression.Length == 0 || char.IsWhiteSpace(sourceExpression[0])
                         || char.IsWhiteSpace(sourceExpression[^1]) || sourceExpression.Any(char.IsControl)
            ? throw new DomainInvariantException(
                "The source expression of a date must not be empty, must not start or end with whitespace and must not contain control characters.")
            : sourceExpression;
        Guard.Defined(kind, "The kind of a date");
        if (precision is { } p)
        {
            Guard.Defined(p, "The precision of a date");
        }

        string Problem(string text) => $"The date '{expression}' ({kind}) {text}";
        foreach (var year in new[] { earliestYear, latestYear })
        {
            if (year is < MinYear or > MaxYear)
            {
                throw new DomainInvariantException(Problem(
                    $"has the astronomical year {year}, outside {MinYear}..{MaxYear} ({HistoricalYears.Format(MinYear)} to {HistoricalYears.Format(MaxYear)})."));
            }
        }

        var (needsEarliest, needsLatest) = kind switch
        {
            HistoricalDateKind.Point or HistoricalDateKind.Range => (true, true),
            HistoricalDateKind.TerminusPostQuem => (true, false),
            HistoricalDateKind.TerminusAnteQuem => (false, true),
            _ => (false, false),
        };
        if (earliestYear.HasValue != needsEarliest || latestYear.HasValue != needsLatest)
        {
            throw new DomainInvariantException(Problem(kind switch
            {
                HistoricalDateKind.Point or HistoricalDateKind.Range => "needs both an earliest and a latest year.",
                HistoricalDateKind.TerminusPostQuem => "needs an earliest year and no latest year (its end is open).",
                HistoricalDateKind.TerminusAnteQuem => "needs a latest year and no earliest year (its start is open).",
                _ => "must have no years: it says that the date is not known.",
            }));
        }

        if (kind == HistoricalDateKind.Unknown)
        {
            if (precision is not null || circa)
            {
                throw new DomainInvariantException(Problem("must have no precision and no circa flag: it says that the date is not known."));
            }
        }
        else if (precision is not { } unit)
        {
            throw new DomainInvariantException(Problem("needs a precision (Year, Decade, Century or Millennium)."));
        }
        else if (earliestYear is { } earliest && latestYear is { } latest)
        {
            if (earliest > latest)
            {
                throw new DomainInvariantException(Problem(
                    $"is reversed: its earliest year {HistoricalYears.Format(earliest)} is after its latest year {HistoricalYears.Format(latest)}."));
            }

            var span = latest - earliest + 1;
            var length = HistoricalYears.UnitLength(unit);
            var valid = kind == HistoricalDateKind.Point
                ? span == length
                : unit == DatePrecision.Year ? span >= 2 : span % length == 0 && span >= 2 * length;
            if (!valid)
            {
                throw new DomainInvariantException(Problem(kind == HistoricalDateKind.Point
                    ? $"spans {span} years; a point at {unit} precision spans exactly {length} year(s). Use a range for more."
                    : unit == DatePrecision.Year
                        ? "spans a single year; record it as a point."
                        : $"spans {span} years; a range at {unit} precision spans a whole number of {length}-year units, at least two."));
            }
        }

        return new HistoricalDate
        {
            Kind = kind,
            EarliestYear = earliestYear,
            LatestYear = latestYear,
            Precision = precision,
            Circa = circa,
            SourceExpression = expression,
        };
    }

    /// <summary>Equal kind, years, precision, circa flag and expression (ordinal, no normalization).</summary>
    public bool SameAs(HistoricalDate other) =>
        other is not null && Kind == other.Kind && EarliestYear == other.EarliestYear && LatestYear == other.LatestYear
        && Precision == other.Precision && Circa == other.Circa
        && string.Equals(SourceExpression, other.SourceExpression, StringComparison.Ordinal);
}

/// <summary>The shape of a <see cref="HistoricalDate"/>.</summary>
public enum HistoricalDateKind
{
    Point = 1,
    Range = 2,
    TerminusPostQuem = 3,
    TerminusAnteQuem = 4,
    Unknown = 5,
}

/// <summary>The precision of the years of a <see cref="HistoricalDate"/>, as stated by the source.</summary>
public enum DatePrecision
{
    Year = 1,
    Decade = 2,
    Century = 3,
    Millennium = 4,
}

/// <summary>The era of a displayed year: before the Common Era or the Common Era. There is no year 0 in either.</summary>
public enum Era
{
    Bce = 1,
    Ce = 2,
}

/// <summary>
/// Conversions between astronomical years (stored) and BCE/CE years (displayed): <c>y ≥ 1</c> is <c>y CE</c>; <c>y ≤ 0</c>
/// is <c>(1 − y) BCE</c>. So 0 is 1 BCE, −99 is 100 BCE, and 1 BCE is directly followed by 1 CE.
/// </summary>
public static class HistoricalYears
{
    /// <summary>The BCE/CE year of an astronomical year. The returned year is always 1 or greater.</summary>
    public static (int Year, Era Era) ToEra(int astronomicalYear) =>
        astronomicalYear >= 1 ? (astronomicalYear, Era.Ce) : (1 - astronomicalYear, Era.Bce);

    /// <summary>The astronomical year of a BCE/CE year. Year 0 does not exist in BCE/CE and is refused.</summary>
    /// <exception cref="DomainInvariantException">The year is 0 or negative, or the era is not defined.</exception>
    public static int FromEra(int year, Era era)
    {
        Guard.Defined(era, "The era");
        return year < 1
            ? throw new DomainInvariantException($"A BCE/CE year is 1 or greater (there is no year 0); it is {year}.")
            : era == Era.Ce ? year : 1 - year;
    }

    /// <summary>
    /// Reads a year written <c>&lt;year&gt; BCE</c> or <c>&lt;year&gt; CE</c> (ASCII digits without sign or leading zero, one
    /// space, the era in capitals), as the curated files write years, and returns its astronomical year.
    /// </summary>
    /// <exception cref="DomainInvariantException">The text is not in that form, or names year 0.</exception>
    public static int Parse(string text)
    {
        ArgumentNullException.ThrowIfNull(text);

        var space = text.IndexOf(' ', StringComparison.Ordinal);
        var digits = space > 0 ? text[..space] : "";
        var era = space > 0 ? text[(space + 1)..] : "";
        if (digits.Length is 0 or > 5 || !digits.All(char.IsAsciiDigit) || (digits.Length > 1 && digits[0] == '0')
            || era is not ("BCE" or "CE"))
        {
            throw new DomainInvariantException(
                $"A year is written '<year> BCE' or '<year> CE' (for example '100 BCE', '90 CE'), with no year 0; '{text}' is not.");
        }

        return FromEra(int.Parse(digits, System.Globalization.CultureInfo.InvariantCulture), era == "BCE" ? Era.Bce : Era.Ce);
    }

    /// <summary>The year as the curated files write it: <c>100 BCE</c>, <c>90 CE</c>.</summary>
    public static string Format(int astronomicalYear)
    {
        var (year, era) = ToEra(astronomicalYear);
        return $"{year} {(era == Era.Bce ? "BCE" : "CE")}";
    }

    /// <summary>The number of years in one unit of a precision: 1, 10, 100 or 1000.</summary>
    public static int UnitLength(DatePrecision precision) => precision switch
    {
        DatePrecision.Year => 1,
        DatePrecision.Decade => 10,
        DatePrecision.Century => 100,
        DatePrecision.Millennium => 1000,
        _ => throw new DomainInvariantException($"The precision '{precision}' is not a defined DatePrecision value."),
    };
}
