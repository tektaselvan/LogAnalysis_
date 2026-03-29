using LogAnalysis.Application.Interfaces.Repositories;
using LogAnalysis.Application.Interfaces.Services;
using Microsoft.Extensions.Logging;
using DomainLogLevel = LogAnalysis.Domain.Enums.LogLevel;

namespace LogAnalysis.Infrastructure.BackgroundJobs;

public class AlertCheckJob(IAlertRepository alertRepository, ILogEntryRepository logEntryRepository,
    INotificationService notificationService, ILogger<AlertCheckJob> logger)
{
    public async Task ExecuteAsync()
    {
        var alerts = await alertRepository.GetAllEnabledAsync();
        var now = DateTime.UtcNow;

        foreach (var alert in alerts)
        {
            var from = now.AddMinutes(-alert.TimeWindowMinutes);
            var count = await logEntryRepository.CountByLevelAsync(DomainLogLevel.Error, from, now);

            if (count >= alert.ThresholdCount)
            {
                alert.Trigger();
                await notificationService.SendAlertAsync(alert, $"Alert '{alert.Name}' triggered: {count} errors in {alert.TimeWindowMinutes} minutes.");
                logger.LogWarning("Alert {AlertName} triggered with {Count} errors", alert.Name, count);
            }
        }
    }
}
