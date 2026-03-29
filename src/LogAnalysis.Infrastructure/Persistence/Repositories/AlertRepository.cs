using LogAnalysis.Application.Interfaces.Repositories;
using LogAnalysis.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace LogAnalysis.Infrastructure.Persistence.Repositories;

public class AlertRepository(ApplicationDbContext context) : IAlertRepository
{
    public async Task<LogAlert?> GetByIdAsync(Guid id, CancellationToken ct = default) => await context.LogAlerts.FindAsync([id], ct);
    public async Task<IEnumerable<LogAlert>> GetAllEnabledAsync(CancellationToken ct = default) => await context.LogAlerts.Where(a => a.IsEnabled).ToListAsync(ct);
    public async Task AddAsync(LogAlert alert, CancellationToken ct = default) { await context.LogAlerts.AddAsync(alert, ct); await context.SaveChangesAsync(ct); }
}
