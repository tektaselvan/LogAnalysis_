using System.Text.RegularExpressions;
using LogAnalysis.Domain.Entities;
using LogAnalysis.Domain.Enums;

namespace LogAnalysis.Infrastructure.Parsers;

public partial class ApacheLogParser : ILogParser
{
    public string Format => "apache";
    private static readonly Regex Pattern = ApacheRegex();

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
            var path = match.Groups["path"].Value;
            var status = int.Parse(match.Groups["status"].Value);
            var level = status >= 500 ? LogLevel.Error : status >= 400 ? LogLevel.Warning : LogLevel.Info;
            entries.Add(LogEntry.Create($"Apache {status}", level, "apache", logSourceId, DateTime.UtcNow, ip, path, status));
        }
        return entries;
    }

    [GeneratedRegex(@"(?<ip>[\d\.]+) \S+ \S+ \[[^\]]+\] ""\w+ (?<path>[^\s]+)[^""]*"" (?<status>\d+)")]
    private static partial Regex ApacheRegex();
}
