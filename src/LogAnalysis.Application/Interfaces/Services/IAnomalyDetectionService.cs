using LogAnalysis.Domain.Entities;

namespace LogAnalysis.Application.Interfaces.Services;

public interface IAnomalyDetectionService
{
    Task<IEnumerable<string>> DetectAsync(IEnumerable<LogEntry> entries, CancellationToken ct = default);
}
