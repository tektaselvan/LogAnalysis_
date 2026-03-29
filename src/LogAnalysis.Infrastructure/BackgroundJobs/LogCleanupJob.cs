using LogAnalysis.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace LogAnalysis.Infrastructure.BackgroundJobs;

public class LogCleanupJob(ApplicationDbContext context, ILogger<LogCleanupJob> logger)
{
    public async Task ExecuteAsync(int retentionDays = 90)
    {
        var cutoff = DateTime.UtcNow.AddDays(-retentionDays);
        var deleted = await context.LogEntries
            .Where(e => e.Timestamp < cutoff)
            .ExecuteDeleteAsync();
        logger.LogInformation("Cleaned up {Count} log entries older than {Cutoff:yyyy-MM-dd}", deleted, cutoff);
    }
}
