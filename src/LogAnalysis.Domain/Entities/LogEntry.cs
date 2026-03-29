using LogAnalysis.Domain.Common;
using LogAnalysis.Domain.Enums;
using LogAnalysis.Domain.Events;

namespace LogAnalysis.Domain.Entities;

public class LogEntry : BaseEntity
{
    public string Message { get; private set; } = string.Empty;
    public LogLevel Level { get; private set; }
    public string Source { get; private set; } = string.Empty;
    public string? StackTrace { get; private set; }
    public string? IpAddress { get; private set; }
    public string? RequestPath { get; private set; }
    public int? StatusCode { get; private set; }
    public long? ResponseTimeMs { get; private set; }
    public DateTime Timestamp { get; private set; }
    public Guid LogSourceId { get; private set; }
    public Dictionary<string, string> Metadata { get; private set; } = new();

    private LogEntry() { }

    public static LogEntry Create(string message, LogLevel level, string source,
        Guid logSourceId, DateTime timestamp, string? ipAddress = null,
        string? requestPath = null, int? statusCode = null,
        long? responseTimeMs = null, string? stackTrace = null)
    {
        var entry = new LogEntry
        {
            Message = message, Level = level, Source = source,
            LogSourceId = logSourceId, Timestamp = timestamp,
            IpAddress = ipAddress, RequestPath = requestPath,
            StatusCode = statusCode, ResponseTimeMs = responseTimeMs,
            StackTrace = stackTrace
        };
        entry.AddDomainEvent(new LogEntryCreatedEvent(entry.Id, level, timestamp));
        return entry;
    }

    public bool IsError() => Level >= LogLevel.Error;
    public bool IsWarning() => Level == LogLevel.Warning;
}
