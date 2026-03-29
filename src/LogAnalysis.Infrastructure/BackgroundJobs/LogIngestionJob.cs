using LogAnalysis.Application.Interfaces.Repositories;
using LogAnalysis.Application.Interfaces.Services;
using Microsoft.Extensions.Logging;

namespace LogAnalysis.Infrastructure.BackgroundJobs;

public class LogIngestionJob(ILogSourceRepository sourceRepository, IFileIngestionService ingestionService, ILogger<LogIngestionJob> logger)
{
    public async Task ExecuteAsync()
    {
        var sources = await sourceRepository.GetAllActiveAsync();
        foreach (var source in sources)
        {
            try
            {
                var count = await ingestionService.IngestAsync(source.Id);
                logger.LogInformation("Ingested {Count} logs from source {SourceId}", count, source.Id);
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Failed to ingest logs from source {SourceId}", source.Id);
            }
        }
    }
}
