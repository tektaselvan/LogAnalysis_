using LogAnalysis.Application.Interfaces.Services;
using LogAnalysis.Domain.ValueObjects;
using MediatR;

namespace LogAnalysis.Application.Features.LogAnalysis.Commands.RunAnalysis;

public class RunAnalysisCommandHandler(ILogAnalysisService analysisService)
    : IRequestHandler<RunAnalysisCommand, Guid>
{
    public async Task<Guid> Handle(RunAnalysisCommand request, CancellationToken ct)
    {
        var timeRange = new TimeRange(request.From, request.To);
        var result = await analysisService.AnalyzeAsync(request.LogSourceId, timeRange, ct);
        return result.Id;
    }
}
