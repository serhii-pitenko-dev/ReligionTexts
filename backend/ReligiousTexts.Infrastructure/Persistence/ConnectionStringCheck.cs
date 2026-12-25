using System.Data.Common;
using Npgsql;

namespace ReligiousTexts.Infrastructure.Persistence;

/// <summary>
/// Checks a connection string with Npgsql's own parser and the validation that building a data source runs, the same
/// steps as <see cref="DependencyInjection.AddInfrastructure"/>. It adds no rules of its own and never opens a
/// connection, so whether the database is reachable, and whether it accepts the credentials, stays a runtime and
/// readiness concern.
/// </summary>
public static class ConnectionStringCheck
{
    /// <returns>
    /// Null when Npgsql accepts the connection string; otherwise why it does not. The reason never quotes the string,
    /// a keyword or a value, because a password may be part of any of them.
    /// </returns>
    public static string? FindProblem(string connectionString)
    {
        try
        {
            _ = new DbConnectionStringBuilder { ConnectionString = connectionString };
        }
        catch (ArgumentException)
        {
            return "its syntax is broken (it must be keyword=value pairs separated by semicolons; check quotes and '=' signs)";
        }

        try
        {
            using var dataSource = new NpgsqlDataSourceBuilder(connectionString).Build();
            return null;
        }
        catch (Exception exception) when (exception is ArgumentException or FormatException or InvalidCastException
            or OverflowException or NotSupportedException or InvalidOperationException)
        {
            return "Npgsql does not accept it (an unknown keyword, a value of the wrong type, or a missing or conflicting setting)";
        }
    }
}
