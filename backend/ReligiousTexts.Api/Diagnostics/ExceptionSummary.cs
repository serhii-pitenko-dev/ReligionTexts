using System.Data.Common;

namespace ReligiousTexts.Api.Diagnostics;

/// <summary>
/// What a log entry or a command's failure line may say about an unexpected exception (INF-11): the exception types,
/// outermost first, and PostgreSQL's error code. Never the messages, the stack trace or other exception data: those can
/// name the database user or quote values from the input or the database.
/// </summary>
internal static class ExceptionSummary
{
    /// <summary>For example <c>Microsoft.EntityFrameworkCore.DbUpdateException &gt; Npgsql.PostgresException</c>.</summary>
    public static string TypeChain(Exception exception) => string.Join(" > ", Chain(exception).Select(TypeName));

    /// <summary>
    /// The SQLSTATE of the first database exception in the chain that has a well-formed one (five digits or upper-case
    /// letters), otherwise null.
    /// </summary>
    public static string? SqlState(Exception exception) =>
        Chain(exception).OfType<DbException>().Select(e => e.SqlState).FirstOrDefault(IsSqlState);

    public static string TypeName(Exception exception) => exception.GetType().FullName ?? exception.GetType().Name;

    private static bool IsSqlState(string? state) =>
        state is { Length: 5 } && state.All(c => char.IsAsciiDigit(c) || char.IsAsciiLetterUpper(c));

    private static IEnumerable<Exception> Chain(Exception exception)
    {
        for (Exception? current = exception; current is not null; current = current.InnerException)
        {
            yield return current;
        }
    }
}
