using System.Text.Json;
using LogAnalysis.Domain.Entities;
using LogAnalysis.Domain.Enums;

namespace LogAnalysis.Infrastructure.Parsers;

public class JsonLogParser : ILogParser
{
    public string Format => "json";

    public async Task<IEnumerable<LogEntry>> ParseAsync(Stream stream, Guid logSourceId, CancellationToken ct = default)
    {
        var entries = new List<LogEntry>();
        using var reader = new StreamReader(stream);
        string? line;
        while ((line = await reader.ReadLineAsync(ct)) != null)
        {
            try
            {
                var doc = JsonDocument.Parse(line);
                var root = doc.RootElement;
                var message = root.TryGetProperty("message", out var msg) ? msg.GetString() ?? "" : line;
                var levelStr = root.TryGetProperty("level", out var lvl) ? lvl.GetString() ?? "info" : "info";
                var level = Enum.TryParse<LogLevel>(levelStr, true, out var parsedLevel) ? parsedLevel : LogLevel.Info;
                var timestamp = root.TryGetProperty("timestamp", out var ts) && ts.TryGetDateTime(out var dt) ? dt : DateTime.UtcNow;
                var source = root.TryGetProperty("source", out var src) ? src.GetString() ?? "json" : "json";
                entries.Add(LogEntry.Create(message, level, source, logSourceId, timestamp));
            }
            catch { /* skip malformed lines */ }
        }
        return entries;
    }
}
