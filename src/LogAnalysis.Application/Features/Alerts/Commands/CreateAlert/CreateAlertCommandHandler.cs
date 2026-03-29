using LogAnalysis.Application.Interfaces.Repositories;
using LogAnalysis.Domain.Entities;
using MediatR;
namespace LogAnalysis.Application.Features.Alerts.Commands.CreateAlert;
public class CreateAlertCommandHandler(IAlertRepository repository) : IRequestHandler<CreateAlertCommand, Guid>
{
    public async Task<Guid> Handle(CreateAlertCommand request, CancellationToken ct)
    {
        var alert = LogAlert.Create(request.Name, request.Pattern, request.Severity, request.ThresholdCount, request.TimeWindowMinutes);
        await repository.AddAsync(alert, ct);
        return alert.Id;
    }
}
