using System.Text.RegularExpressions;
using LogAnalysis.Domain.Entities;
using LogAnalysis.Domain.Enums;

namespace LogAnalysis.Infrastructure.Parsers;

public partial class NginxLogParser : ILogParser
{
    // 127.0.0.1 - - [10/Jan/2024:10:00:00 +0000] "GET /api/health HTTP/1.1" 200 512 "-" "Mozilla/5.0"
    private static readonly Regex Pattern = NginxRegex();

    public string Format => "nginx";

    public async Task<IEnumerable<LogEntry>> ParseAsync(Stream stream, Guid logSourceId, CancellationToken ct = default)
    {
        var entries = new List<LogEntry>();
        using var reader = new StreamReader(stream);
        string? line;
        while ((line = await reader.ReadLineAsync(ct)) != null)
        {
            var match = Pattern.Match(line);
            if (!match.Success) continue;

            var ip = match.Groups["ip"].Value;
            var dateStr = match.Groups["date"].Value;
            var method = match.Groups["method"].Value;
            var path = match.Groups["path"].Value;
            var status = int.Parse(match.Groups["status"].Value);
            var level = status >= 500 ? LogLevel.Error : status >= 400 ? LogLevel.Warning : LogLevel.Info;

            if (!DateTime.TryParseExact(dateStr, "dd/MMM/yyyy:HH:mm:ss zzz",
                System.Globalization.CultureInfo.InvariantCulture,
                System.Globalization.DateTimeStyles.None, out var timestamp))
                timestamp = DateTime.UtcNow;

            entries.Add(LogEntry.Create($"{method} {path} {status}", level, "nginx",
                logSourceId, timestamp, ip, path, status));
        }
        return entries;
    }

    [GeneratedRegex(@"(?<ip>[\d\.]+) - - \[(?<date>[^\]]+)\] ""(?<method>\w+) (?<path>[^\s]+)[^""]*"" (?<status>\d+)")]
    private static partial Regex NginxRegex();
}
