using LogAnalysis.Application.Interfaces.Repositories;
using MediatR;

namespace LogAnalysis.Application.Features.LogEntries.Queries.SearchLogs;

public class SearchLogsQueryHandler(ILogEntryRepository repository)
    : IRequestHandler<SearchLogsQuery, IEnumerable<SearchLogsDto>>
{
    public async Task<IEnumerable<SearchLogsDto>> Handle(SearchLogsQuery request, CancellationToken ct)
    {
        var entries = await repository.SearchAsync(request.Keyword, request.Level, request.SourceId, request.From, request.To, ct);
        return entries.Select(e => new SearchLogsDto(e.Id, e.Message, e.Level, e.Timestamp, e.Source));
    }
}
