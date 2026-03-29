using LogAnalysis.Domain.Entities;

namespace LogAnalysis.Application.Interfaces.Repositories;

public interface ILogSourceRepository
{
    Task<LogSource?> GetByIdAsync(Guid id, CancellationToken ct = default);
    Task<IEnumerable<LogSource>> GetAllActiveAsync(CancellationToken ct = default);
    Task AddAsync(LogSource logSource, CancellationToken ct = default);
    Task UpdateAsync(LogSource logSource, CancellationToken ct = default);
}
