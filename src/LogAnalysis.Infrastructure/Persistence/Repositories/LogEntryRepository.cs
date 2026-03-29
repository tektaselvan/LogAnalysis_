using LogAnalysis.Application.Interfaces.Repositories;
using LogAnalysis.Domain.Entities;
using LogAnalysis.Domain.Enums;
using Microsoft.EntityFrameworkCore;

namespace LogAnalysis.Infrastructure.Persistence.Repositories;

public class LogEntryRepository(ApplicationDbContext context) : ILogEntryRepository
{
    public async Task<LogEntry?> GetByIdAsync(Guid id, CancellationToken ct = default)
        => await context.LogEntries.FindAsync([id], ct);

    public async Task<(IEnumerable<LogEntry> Items, int Total)> GetPagedAsync(int page, int pageSize, CancellationToken ct = default)
    {
        var query = context.LogEntries.OrderByDescending(e => e.Timestamp);
        var total = await query.CountAsync(ct);
        var items = await query.Skip((page - 1) * pageSize).Take(pageSize).ToListAsync(ct);
        return (items, total);
    }

    public async Task<IEnumerable<LogEntry>> SearchAsync(string? keyword, LogLevel? level, Guid? sourceId, DateTime? from, DateTime? to, CancellationToken ct = default)
    {
        var q = context.LogEntries.AsQueryable();
        if (!string.IsNullOrWhiteSpace(keyword)) q = q.Where(e => e.Message.Contains(keyword));
        if (level.HasValue) q = q.Where(e => e.Level >= level.Value);
        if (sourceId.HasValue) q = q.Where(e => e.LogSourceId == sourceId.Value);
        if (from.HasValue) q = q.Where(e => e.Timestamp >= from.Value);
        if (to.HasValue) q = q.Where(e => e.Timestamp <= to.Value);
        return await q.OrderByDescending(e => e.Timestamp).ToListAsync(ct);
    }

    public async Task<int> CountByLevelAsync(LogLevel level, DateTime from, DateTime to, CancellationToken ct = default)
        => await context.LogEntries.CountAsync(e => e.Level >= level && e.Timestamp >= from && e.Timestamp <= to, ct);

    public async Task AddAsync(LogEntry logEntry, CancellationToken ct = default)
    {
        await context.LogEntries.AddAsync(logEntry, ct);
        await context.SaveChangesAsync(ct);
    }

    public async Task AddRangeAsync(IEnumerable<LogEntry> logEntries, CancellationToken ct = default)
    {
        await context.LogEntries.AddRangeAsync(logEntries, ct);
        await context.SaveChangesAsync(ct);
    }

    public async Task DeleteAsync(Guid id, CancellationToken ct = default)
    {
        var entry = await GetByIdAsync(id, ct);
        if (entry != null) { context.LogEntries.Remove(entry); await context.SaveChangesAsync(ct); }
    }
}
