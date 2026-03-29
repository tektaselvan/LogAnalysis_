using LogAnalysis.Domain.Entities;

namespace LogAnalysis.Application.Interfaces.Repositories;

public interface IAlertRepository
{
    Task<LogAlert?> GetByIdAsync(Guid id, CancellationToken ct = default);
    Task<IEnumerable<LogAlert>> GetAllEnabledAsync(CancellationToken ct = default);
    Task AddAsync(LogAlert alert, CancellationToken ct = default);
}
