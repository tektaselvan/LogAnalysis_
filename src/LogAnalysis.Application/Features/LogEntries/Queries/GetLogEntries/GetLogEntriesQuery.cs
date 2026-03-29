using MediatR;

namespace LogAnalysis.Application.Features.LogEntries.Queries.GetLogEntries;

public record GetLogEntriesQuery(int Page = 1, int PageSize = 50) : IRequest<(IEnumerable<LogEntryDto> Items, int Total)>;
