using LogAnalysis.Domain.Enums;
using MediatR;

namespace LogAnalysis.Application.Features.LogEntries.Commands.CreateLogEntry;

public record CreateLogEntryCommand(
    string Message, LogLevel Level, string Source,
    Guid LogSourceId, DateTime Timestamp,
    string? IpAddress, string? RequestPath,
    int? StatusCode, long? ResponseTimeMs,
    string? StackTrace) : IRequest<Guid>;
