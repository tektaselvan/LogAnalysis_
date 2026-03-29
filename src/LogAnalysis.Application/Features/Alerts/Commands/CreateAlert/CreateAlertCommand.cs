using LogAnalysis.Domain.Enums;
using MediatR;
namespace LogAnalysis.Application.Features.Alerts.Commands.CreateAlert;
public record CreateAlertCommand(string Name, string Pattern, AlertSeverity Severity, int ThresholdCount, int TimeWindowMinutes) : IRequest<Guid>;
