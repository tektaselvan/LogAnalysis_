using LogAnalysis.Application.Interfaces.Repositories;
using LogAnalysis.Application.Interfaces.Services;
using LogAnalysis.Domain.Entities;
using LogAnalysis.Domain.Enums;
using LogAnalysis.Domain.ValueObjects;

namespace LogAnalysis.Infrastructure.Services;

public class LogAnalysisService(ILogEntryRepository logEntryRepository, IAnomalyDetectionService anomalyDetection)
    : ILogAnalysisService
{
    public async Task<LogAnalysisResult> AnalyzeAsync(Guid logSourceId, TimeRange timeRange, CancellationToken ct = default)
    {
        var entries = (await logEntryRepository.SearchAsync(null, null, logSourceId, timeRange.From, timeRange.To, ct)).ToList();
        var errors = entries.Count(e => e.Level >= LogLevel.Error);
        var warnings = entries.Count(e => e.Level == LogLevel.Warning);
        var avgResp = entries.Where(e => e.ResponseTimeMs.HasValue).Select(e => (double)e.ResponseTimeMs!.Value).DefaultIfEmpty(0).Average();
        var topErrors = entries.Where(e => e.IsError()).GroupBy(e => e.Message[..Math.Min(e.Message.Length, 100)])
            .OrderByDescending(g => g.Count()).Take(5).Select(g => g.Key).ToList();
        var anomalies = (await anomalyDetection.DetectAsync(entries, ct)).ToList();

        return LogAnalysisResult.Create(logSourceId, timeRange.From, timeRange.To,
            entries.Count, errors, warnings, avgResp, topErrors, anomalies);
    }
}
