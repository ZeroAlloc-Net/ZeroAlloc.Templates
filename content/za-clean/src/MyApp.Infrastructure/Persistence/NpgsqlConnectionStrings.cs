using System.Data.Common;
using Npgsql;

namespace MyApp.Infrastructure.Persistence;

/// <summary>
/// Npgsql connection-string defaults for throughput. What each one is worth here is measured in
/// https://github.com/ZeroAlloc-Net/ZeroAlloc.Templates/blob/main/docs/benchmarks/2026-10-22-template-capacity.md.
/// </summary>
public static class NpgsqlConnectionStrings
{
    /// <summary>
    /// Turns on <c>Max Auto Prepare</c> when the connection string does not set it. It is off by
    /// default in Npgsql: Npgsql prepares a statement once it has run a few times on a physical
    /// connection, so the server skips parse and plan on every later call. Every statement in this
    /// app repeats. Npgsql 11 removed multiplexing, so this no longer sets it.
    /// </summary>
    public static string WithThroughputDefaults(string connectionString)
    {
        var builder = new NpgsqlConnectionStringBuilder(connectionString);

        // The normalised string lists only the keys that were set, under their canonical names,
        // so a synonym such as MaxAutoPrepare still counts as set.
        var explicitlySet = new DbConnectionStringBuilder { ConnectionString = builder.ConnectionString };
        if (!explicitlySet.ContainsKey("Max Auto Prepare"))
        {
            builder.MaxAutoPrepare = 20;
        }
        return builder.ConnectionString;
    }
}
