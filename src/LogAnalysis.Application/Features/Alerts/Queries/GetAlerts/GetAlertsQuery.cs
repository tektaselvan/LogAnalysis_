using MediatR;
namespace LogAnalysis.Application.Features.Alerts.Queries.GetAlerts;
public record GetAlertsQuery : IRequest<IEnumerable<AlertDto>>;
