using LogAnalysis.Domain.Entities;
using LogAnalysis.Domain.Enums;

namespace LogAnalysis.Application.Interfaces.Repositories;

public interface ILogEntryRepository
{
    Task<LogEntry?> GetByIdAsync(Guid id, CancellationToken ct = default);
    Task<(IEnumerable<LogEntry> Items, int Total)> GetPagedAsync(int page, int pageSize, CancellationToken ct = default);
    Task<IEnumerable<LogEntry>> SearchAsync(string? keyword, LogLevel? level, Guid? sourceId, DateTime? from, DateTime? to, CancellationToken ct = default);
    Task<int> CountByLevelAsync(LogLevel level, DateTime from, DateTime to, CancellationToken ct = default);
    Task AddAsync(LogEntry logEntry, CancellationToken ct = default);
    Task AddRangeAsync(IEnumerable<LogEntry> logEntries, CancellationToken ct = default);
    Task DeleteAsync(Guid id, CancellationToken ct = default);
}
