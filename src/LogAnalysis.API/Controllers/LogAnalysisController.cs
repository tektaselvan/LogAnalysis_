using LogAnalysis.Application.Features.LogAnalysis.Commands.RunAnalysis;
using LogAnalysis.Application.Features.LogAnalysis.Queries.GetAnalysisResult;
using LogAnalysis.Application.Features.LogAnalysis.Queries.GetErrorSummary;
using LogAnalysis.Application.Features.LogAnalysis.Queries.GetLogStatistics;
using Microsoft.AspNetCore.Mvc;

namespace LogAnalysis.API.Controllers;

public class LogAnalysisController : BaseApiController
{
    [HttpPost("run")]
    public async Task<IActionResult> RunAnalysis([FromBody] RunAnalysisCommand command)
    {
        var id = await Mediator.Send(command);
        return Ok(new { resultId = id });
    }

    [HttpGet("results/{resultId:guid}")]
    public async Task<IActionResult> GetResult(Guid resultId)
        => Ok(await Mediator.Send(new GetAnalysisResultQuery(resultId)));

    [HttpGet("statistics")]
    public async Task<IActionResult> GetStatistics([FromQuery] Guid logSourceId, [FromQuery] DateTime from, [FromQuery] DateTime to)
        => Ok(await Mediator.Send(new GetLogStatisticsQuery(logSourceId, from, to)));

    [HttpGet("errors/summary")]
    public async Task<IActionResult> GetErrorSummary([FromQuery] Guid logSourceId, [FromQuery] DateTime from, [FromQuery] DateTime to)
        => Ok(await Mediator.Send(new GetErrorSummaryQuery(logSourceId, from, to)));
}
