using LogAnalysis.Application.Interfaces.Services;
using LogAnalysis.Domain.Entities;
using LogAnalysis.Domain.Enums;

namespace LogAnalysis.Infrastructure.Services;

public class AnomalyDetectionService : IAnomalyDetectionService
{
    public Task<IEnumerable<string>> DetectAsync(IEnumerable<LogEntry> entries, CancellationToken ct = default)
    {
        var anomalies = new List<string>();
        var list = entries.ToList();

        // Spike detection: >10 errors in 1 minute
        var errorsByMinute = list.Where(e => e.IsError())
            .GroupBy(e => new DateTime(e.Timestamp.Year, e.Timestamp.Month, e.Timestamp.Day, e.Timestamp.Hour, e.Timestamp.Minute, 0));
        foreach (var group in errorsByMinute.Where(g => g.Count() > 10))
            anomalies.Add($"Error spike detected at {group.Key:yyyy-MM-dd HH:mm}: {group.Count()} errors");

        // Slow response detection: >3000ms
        var slowRequests = list.Where(e => e.ResponseTimeMs > 3000).ToList();
        if (slowRequests.Count > 5)
            anomalies.Add($"High number of slow requests ({slowRequests.Count}) detected. Avg: {slowRequests.Average(e => e.ResponseTimeMs):F0}ms");

        return Task.FromResult<IEnumerable<string>>(anomalies);
    }
}
