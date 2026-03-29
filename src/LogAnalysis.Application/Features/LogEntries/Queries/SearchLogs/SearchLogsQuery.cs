using LogAnalysis.Domain.Enums;
using MediatR;

namespace LogAnalysis.Application.Features.LogEntries.Queries.SearchLogs;

public record SearchLogsQuery(
    string? Keyword, LogLevel? Level, Guid? SourceId,
    DateTime? From, DateTime? To) : IRequest<IEnumerable<SearchLogsDto>>;
