using LogAnalysis.Application.Interfaces.Repositories;
using LogAnalysis.Domain.Enums;
using MediatR;

namespace LogAnalysis.Application.Features.LogAnalysis.Queries.GetErrorSummary;

public class GetErrorSummaryQueryHandler(ILogEntryRepository repository)
    : IRequestHandler<GetErrorSummaryQuery, ErrorSummaryDto>
{
    public async Task<ErrorSummaryDto> Handle(GetErrorSummaryQuery request, CancellationToken ct)
    {
        var entries = await repository.SearchAsync(null, LogLevel.Error, request.LogSourceId, request.From, request.To, ct);
        var groups = entries
            .GroupBy(e => e.Message[..Math.Min(e.Message.Length, 100)])
            .Select(g => new ErrorGroupDto(g.Key, g.Count(), g.Max(e => e.Timestamp)))
            .OrderByDescending(g => g.Count)
            .Take(10);
        return new ErrorSummaryDto(groups, groups.Sum(g => g.Count));
    }
}
