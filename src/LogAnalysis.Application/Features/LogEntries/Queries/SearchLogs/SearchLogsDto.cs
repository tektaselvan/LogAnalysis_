using LogAnalysis.Domain.Enums;

namespace LogAnalysis.Application.Features.LogEntries.Queries.SearchLogs;

public record SearchLogsDto(Guid Id, string Message, LogLevel Level, DateTime Timestamp, string Source);
