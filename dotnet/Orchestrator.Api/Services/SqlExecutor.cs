using Dapper;
using MySql.Data.MySqlClient;
using System.Text.RegularExpressions;

public class SqlExecutor
{
    // basic safety and execution
    private static readonly string[] BannedKeywords = new[] { "DROP ", "DELETE ", "TRUNCATE ", "ALTER ", "CREATE ", "UPDATE " };

    public async Task<ExecutionResult> ExecuteAsync(string connStr, string sql, int maxRows = 200, CancellationToken ct = default)
    {
        // safety check
        var upper = sql.ToUpperInvariant();
        if (BannedKeywords.Any(k => upper.Contains(k))) throw new InvalidOperationException("SQL contains banned operations.");

        // ensure LIMIT for sampling if no LIMIT present
        if (!Regex.IsMatch(upper, @"\bLIMIT\b")) sql = $"{sql.Trim().TrimEnd(';')} LIMIT {maxRows};";

        using var conn = new MySqlConnection(connStr);
        await conn.OpenAsync(ct);
        var rows = (await conn.QueryAsync(sql)).ToList();
        return new ExecutionResult { RowCount = rows.Count, Rows = rows };
    }
}

public class ExecutionResult { public int RowCount { get; set; } public object Rows { get; set; } }
