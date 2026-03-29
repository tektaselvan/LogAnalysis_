using LogAnalysis.Application.Interfaces.Repositories;
using MediatR;
namespace LogAnalysis.Application.Features.Alerts.Queries.GetAlerts;
public class GetAlertsQueryHandler(IAlertRepository repository) : IRequestHandler<GetAlertsQuery, IEnumerable<AlertDto>>
{
    public async Task<IEnumerable<AlertDto>> Handle(GetAlertsQuery request, CancellationToken ct)
    {
        var alerts = await repository.GetAllEnabledAsync(ct);
        return alerts.Select(a => new AlertDto(a.Id, a.Name, a.Pattern, a.Severity, a.ThresholdCount, a.TimeWindowMinutes, a.IsEnabled, a.LastTriggeredAt));
    }
}
