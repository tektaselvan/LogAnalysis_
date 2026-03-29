using LogAnalysis.Domain.Entities;
using LogAnalysis.Domain.ValueObjects;

namespace LogAnalysis.Application.Interfaces.Services;

public interface ILogAnalysisService
{
    Task<LogAnalysisResult> AnalyzeAsync(Guid logSourceId, TimeRange timeRange, CancellationToken ct = default);
}
