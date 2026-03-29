using LogAnalysis.Domain.Entities;
using LogAnalysis.Domain.Enums;

namespace LogAnalysis.Infrastructure.Parsers;

public class IisLogParser : ILogParser
{
    public string Format => "iis";

    public async Task<IEnumerable<LogEntry>> ParseAsync(Stream stream, Guid logSourceId, CancellationToken ct = default)
    {
        var entries = new List<LogEntry>();
        using var reader = new StreamReader(stream);
        string? line;
        string[]? fields = null;
        while ((line = await reader.ReadLineAsync(ct)) != null)
        {
            if (line.StartsWith("#Fields:")) { fields = line[9..].Trim().Split(' '); continue; }
            if (line.StartsWith("#")) continue;
            if (fields == null) continue;
            var parts = line.Split(' ');
            var dict = fields.Zip(parts).ToDictionary(x => x.First, x => x.Second);
            dict.TryGetValue("cs-uri-stem", out var path);
            dict.TryGetValue("c-ip", out var ip);
            dict.TryGetValue("sc-status", out var statusStr);
            dict.TryGetValue("time-taken", out var timeTakenStr);
            int.TryParse(statusStr, out var status);
            long.TryParse(timeTakenStr, out var timeTaken);
            var level = status >= 500 ? LogLevel.Error : status >= 400 ? LogLevel.Warning : LogLevel.Info;
            entries.Add(LogEntry.Create($"IIS {status} {path}", level, "iis", logSourceId, DateTime.UtcNow, ip, path, status, timeTaken));
        }
        return entries;
    }
}
