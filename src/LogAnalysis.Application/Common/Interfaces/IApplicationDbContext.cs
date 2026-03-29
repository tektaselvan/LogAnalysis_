using LogAnalysis.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace LogAnalysis.Application.Common.Interfaces;

public interface IApplicationDbContext
{
    DbSet<LogEntry> LogEntries { get; }
    DbSet<LogSource> LogSources { get; }
    DbSet<LogAlert> LogAlerts { get; }
    DbSet<LogAnalysisResult> LogAnalysisResults { get; }
    Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
}
