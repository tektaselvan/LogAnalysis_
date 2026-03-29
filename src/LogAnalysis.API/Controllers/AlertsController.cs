using LogAnalysis.Application.Features.Alerts.Commands.CreateAlert;
using LogAnalysis.Application.Features.Alerts.Queries.GetAlerts;
using Microsoft.AspNetCore.Mvc;

namespace LogAnalysis.API.Controllers;

public class AlertsController : BaseApiController
{
    [HttpGet]
    public async Task<IActionResult> GetAll() => Ok(await Mediator.Send(new GetAlertsQuery()));

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateAlertCommand command)
    {
        var id = await Mediator.Send(command);
        return Ok(new { id });
    }
}
