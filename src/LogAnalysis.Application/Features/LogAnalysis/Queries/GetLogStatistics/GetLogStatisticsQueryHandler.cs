using LogAnalysis.Application.Interfaces.Repositories;
using LogAnalysis.Domain.Enums;
using MediatR;

namespace LogAnalysis.Application.Features.LogAnalysis.Queries.GetLogStatistics;

public class GetLogStatisticsQueryHandler(ILogEntryRepository repository)
    : IRequestHandler<GetLogStatisticsQuery, LogStatisticsDto>
{
    public async Task<LogStatisticsDto> Handle(GetLogStatisticsQuery request, CancellationToken ct)
    {
        var entries = await repository.SearchAsync(null, null, request.LogSourceId, request.From, request.To, ct);
        var list = entries.ToList();
        var errors = list.Count(e => e.Level >= LogLevel.Error);
        var warnings = list.Count(e => e.Level == LogLevel.Warning);
        var infos = list.Count(e => e.Level == LogLevel.Info);
        var avgResp = list.Where(e => e.ResponseTimeMs.HasValue).Select(e => (double)e.ResponseTimeMs!.Value).DefaultIfEmpty(0).Average();
        var errorRate = list.Count == 0 ? 0 : (double)errors / list.Count * 100;
        return new LogStatisticsDto(list.Count, errors, warnings, infos, errorRate, avgResp, request.From, request.To);
    }
}
