using LogAnalysis.Application.Interfaces.Repositories;
using LogAnalysis.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace LogAnalysis.Infrastructure.Persistence.Repositories;

public class LogSourceRepository(ApplicationDbContext context) : ILogSourceRepository
{
    public async Task<LogSource?> GetByIdAsync(Guid id, CancellationToken ct = default) => await context.LogSources.FindAsync([id], ct);
    public async Task<IEnumerable<LogSource>> GetAllActiveAsync(CancellationToken ct = default) => await context.LogSources.Where(s => s.IsActive).ToListAsync(ct);
    public async Task AddAsync(LogSource logSource, CancellationToken ct = default) { await context.LogSources.AddAsync(logSource, ct); await context.SaveChangesAsync(ct); }
    public async Task UpdateAsync(LogSource logSource, CancellationToken ct = default) { context.LogSources.Update(logSource); await context.SaveChangesAsync(ct); }
}
