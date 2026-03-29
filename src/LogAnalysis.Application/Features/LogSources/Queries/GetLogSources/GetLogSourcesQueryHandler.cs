using LogAnalysis.Application.Interfaces.Repositories;
using MediatR;
namespace LogAnalysis.Application.Features.LogSources.Queries.GetLogSources;
public class GetLogSourcesQueryHandler(ILogSourceRepository repository) : IRequestHandler<GetLogSourcesQuery, IEnumerable<LogSourceDto>>
{
    public async Task<IEnumerable<LogSourceDto>> Handle(GetLogSourcesQuery request, CancellationToken ct)
    {
        var sources = await repository.GetAllActiveAsync(ct);
        return sources.Select(s => new LogSourceDto(s.Id, s.Name, s.Description, s.Type, s.IsActive, s.LastIngestionAt));
    }
}
