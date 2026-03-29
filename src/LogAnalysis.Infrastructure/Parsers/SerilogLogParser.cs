using System.Text.Json;
using LogAnalysis.Domain.Entities;
using LogAnalysis.Domain.Enums;

namespace LogAnalysis.Infrastructure.Parsers;

public class SerilogLogParser : ILogParser
{
    public string Format => "serilog";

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
                var message = root.TryGetProperty("RenderedMessage", out var msg) ? msg.GetString() ?? "" : "";
                var levelStr = root.TryGetProperty("Level", out var lvl) ? lvl.GetString() ?? "Information" : "Information";
                var level = levelStr switch
                {
                    "Verbose" => LogLevel.Trace,
                    "Debug" => LogLevel.Debug,
                    "Information" => LogLevel.Info,
                    "Warning" => LogLevel.Warning,
                    "Error" => LogLevel.Error,
                    "Fatal" => LogLevel.Fatal,
                    _ => LogLevel.Info
                };
                var timestamp = root.TryGetProperty("Timestamp", out var ts) && ts.TryGetDateTime(out var dt) ? dt : DateTime.UtcNow;
                var ex = root.TryGetProperty("Exception", out var exc) ? exc.GetString() : null;
                entries.Add(LogEntry.Create(message, level, "serilog", logSourceId, timestamp, stackTrace: ex));
            }
            catch { }
        }
        return entries;
    }
}
