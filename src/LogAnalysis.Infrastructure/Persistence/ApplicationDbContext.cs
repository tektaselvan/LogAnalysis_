using LogAnalysis.Application.Common.Interfaces;
using LogAnalysis.Domain.Common;
using LogAnalysis.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace LogAnalysis.Infrastructure.Persistence;

public class ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
    : DbContext(options), IApplicationDbContext
{
    public DbSet<LogEntry> LogEntries => Set<LogEntry>();
    public DbSet<LogSource> LogSources => Set<LogSource>();
    public DbSet<LogAlert> LogAlerts => Set<LogAlert>();
    public DbSet<LogAnalysisResult> LogAnalysisResults => Set<LogAnalysisResult>();

    protected override void OnModelCreating(ModelBuilder builder)
    {
        builder.ApplyConfigurationsFromAssembly(typeof(ApplicationDbContext).Assembly);
        base.OnModelCreating(builder);
    }

    public override async Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        foreach (var entry in ChangeTracker.Entries<BaseEntity>())
        {
            if (entry.State == EntityState.Modified)
                entry.Entity.GetType().GetProperty("UpdatedAt")?.SetValue(entry.Entity, DateTime.UtcNow);
        }
        return await base.SaveChangesAsync(cancellationToken);
    }
}
