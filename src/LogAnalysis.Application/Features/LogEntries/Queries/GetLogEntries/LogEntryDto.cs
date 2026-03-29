using LogAnalysis.Domain.Enums;

namespace LogAnalysis.Application.Features.LogEntries.Queries.GetLogEntries;

public record LogEntryDto(
    Guid Id, string Message, LogLevel Level, string Source,
    string? IpAddress, string? RequestPath, int? StatusCode,
    long? ResponseTimeMs, DateTime Timestamp, Guid LogSourceId);
