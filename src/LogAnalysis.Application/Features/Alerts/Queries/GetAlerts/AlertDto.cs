using LogAnalysis.Domain.Enums;
namespace LogAnalysis.Application.Features.Alerts.Queries.GetAlerts;
public record AlertDto(Guid Id, string Name, string Pattern, AlertSeverity Severity, int ThresholdCount, int TimeWindowMinutes, bool IsEnabled, DateTime? LastTriggeredAt);
