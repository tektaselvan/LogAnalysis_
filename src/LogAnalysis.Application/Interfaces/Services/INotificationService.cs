using LogAnalysis.Domain.Entities;

namespace LogAnalysis.Application.Interfaces.Services;

public interface INotificationService
{
    Task SendAlertAsync(LogAlert alert, string message, CancellationToken ct = default);
}
