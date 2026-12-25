using System.Data.Common;
using System.Text.Json;
using System.Xml;
using Microsoft.EntityFrameworkCore;
using ReligiousTexts.Application.Common.Exceptions;
using ReligiousTexts.Application.Library.Curation;
using ReligiousTexts.Application.Sources.Curation;
using ReligiousTexts.Domain.Common;
using ReligiousTexts.Domain.Ingestion;

namespace ReligiousTexts.Application.Ingestion.Jobs;

/// <summary>How an attempt's error is reported and whether a retry can help (M08).</summary>
internal static class ImportJobFailure
{
    private const string UniqueViolation = "23505";

    /// <summary>
    /// Permanent: rules, rights, format, hash and configuration errors, and database integrity or trigger errors; a retry
    /// would fail the same way. Retryable: I/O, network, timeouts and transient or connection-level database errors, and
    /// anything unknown (bounded by the job's attempts). A unique violation (SQLSTATE 23505) is retryable: two jobs of
    /// different profiles that share a new work (M08: the Dhammapada's Pali edition and English translation) can both try
    /// to create it, and the one that loses the race finds it on its next attempt. A unique violation that repeats still
    /// ends the job after its attempts.
    /// </summary>
    public static ImportJobErrorKind Classify(Exception exception) => exception switch
    {
        LeaseLostException => ImportJobErrorKind.LeaseLost,
        DomainRuleException or DomainInvariantException or NotFoundException or SourceFormatException
            or CuratedCatalogueRecordsException or CuratedSourceRecordsException or InvalidDataException or XmlException or JsonException or FormatException => ImportJobErrorKind.Permanent,
        DbUpdateConcurrencyException => ImportJobErrorKind.Retryable,
        DbUpdateException { InnerException: DbException inner } => ClassifyDatabase(inner),
        DbException database => ClassifyDatabase(database),
        AggregateException { InnerExceptions.Count: 1 } aggregate => Classify(aggregate.InnerExceptions[0]),
        _ when exception.InnerException is DbException inner => ClassifyDatabase(inner),
        _ => ImportJobErrorKind.Retryable,
    };

    private static ImportJobErrorKind ClassifyDatabase(DbException exception)
    {
        if (exception.IsTransient)
        {
            return ImportJobErrorKind.Retryable;
        }

        // SQLSTATE class 23 (integrity constraint), 22 (data exception), 42 (syntax or access rule), P0 (raised by a trigger);
        // 23505 (unique violation) is a concurrent creation of the same keyed record (see Classify).
        var state = exception.SqlState ?? string.Empty;
        if (state == UniqueViolation)
        {
            return ImportJobErrorKind.Retryable;
        }

        return state.StartsWith("23", StringComparison.Ordinal) || state.StartsWith("22", StringComparison.Ordinal)
            || state.StartsWith("42", StringComparison.Ordinal) || state.StartsWith("P0", StringComparison.Ordinal)
            ? ImportJobErrorKind.Permanent
            : ImportJobErrorKind.Retryable;
    }

    /// <summary>A message for the run and the job: the error's type and text, without connection details.</summary>
    public static string Describe(Exception exception)
    {
        var message = exception switch
        {
            SourceFormatException format => $"Source validation failed: {string.Join(" | ", format.Findings)}",
            LeaseLostException lost => lost.Message,
            OperationCanceledException => "The attempt was stopped (cancelled, timed out or shut down). Nothing was published.",
            DbUpdateException { InnerException: DbException inner } => $"{exception.GetType().Name}: SQLSTATE {inner.SqlState}: {inner.Message}",
            DbException database => $"{exception.GetType().Name}: SQLSTATE {database.SqlState}: {database.Message}",
            _ => $"{exception.GetType().Name}: {exception.Message}",
        };

        return ImportJob.Truncate(message);
    }
}
