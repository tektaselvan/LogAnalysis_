using LogAnalysis.Application.Features.LogSources.Commands.CreateLogSource;
using LogAnalysis.Application.Features.LogSources.Commands.UpdateLogSource;
using LogAnalysis.Application.Features.LogSources.Queries.GetLogSources;
using Microsoft.AspNetCore.Mvc;

namespace LogAnalysis.API.Controllers;

public class LogSourcesController : BaseApiController
{
    [HttpGet]
    public async Task<IActionResult> GetAll() => Ok(await Mediator.Send(new GetLogSourcesQuery()));

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateLogSourceCommand command)
    {
        var id = await Mediator.Send(command);
        return Ok(new { id });
    }

    [HttpPatch("{id:guid}")]
    public async Task<IActionResult> Update(Guid id, [FromBody] bool isActive)
    {
        await Mediator.Send(new UpdateLogSourceCommand(id, isActive));
        return NoContent();
    }
}
