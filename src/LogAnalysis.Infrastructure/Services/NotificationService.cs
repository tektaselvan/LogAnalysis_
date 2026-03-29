using LogAnalysis.Application.Interfaces.Services;
using LogAnalysis.Domain.Entities;
using Microsoft.Extensions.Logging;

namespace LogAnalysis.Infrastructure.Services;

public class NotificationService(ILogger<NotificationService> logger) : INotificationService
{
    public Task SendAlertAsync(LogAlert alert, string message, CancellationToken ct = default)
    {
        // Gerçek implementasyon: email, slack vb.
        logger.LogWarning("ALERT [{Severity}] {AlertName}: {Message}", alert.Severity, alert.Name, message);
        return Task.CompletedTask;
    }
}
