using LogAnalysis.Application.Interfaces.Repositories;
using LogAnalysis.Domain.Enums;
using MediatR;

namespace LogAnalysis.Application.Features.LogEntries.Queries.GetLogEntries;

public class GetLogEntriesQueryHandler(ILogEntryRepository repository)
    : IRequestHandler<GetLogEntriesQuery, (IEnumerable<LogEntryDto> Items, int Total)>
{
    public async Task<(IEnumerable<LogEntryDto> Items, int Total)> Handle(GetLogEntriesQuery request, CancellationToken ct)
    {
        var (items, total) = await repository.GetPagedAsync(request.Page, request.PageSize, ct);
        var dtos = items.Select(e => new LogEntryDto(e.Id, e.Message, e.Level, e.Source,
            e.IpAddress, e.RequestPath, e.StatusCode, e.ResponseTimeMs, e.Timestamp, e.LogSourceId));
        return (dtos, total);
    }
}
