using LogAnalysis.Application.Features.LogEntries.Commands.BulkImportLogs;
using LogAnalysis.Application.Features.LogEntries.Commands.CreateLogEntry;
using LogAnalysis.Application.Features.LogEntries.Commands.DeleteLogEntry;
using LogAnalysis.Application.Features.LogEntries.Queries.GetLogEntries;
using LogAnalysis.Application.Features.LogEntries.Queries.GetLogEntryById;
using LogAnalysis.Application.Features.LogEntries.Queries.SearchLogs;
using Microsoft.AspNetCore.Mvc;
using DomainLogLevel = LogAnalysis.Domain.Enums.LogLevel;

namespace LogAnalysis.API.Controllers;

public class LogEntriesController : BaseApiController
{
    [HttpGet]
    public async Task<IActionResult> GetAll([FromQuery] int page = 1, [FromQuery] int pageSize = 50)
    {
        var (items, total) = await Mediator.Send(new GetLogEntriesQuery(page, pageSize));
        return Ok(new { items, total, page, pageSize });
    }

    [HttpGet("{id:guid}")]
    public async Task<IActionResult> GetById(Guid id)
        => Ok(await Mediator.Send(new GetLogEntryByIdQuery(id)));

    [HttpGet("search")]
    public async Task<IActionResult> Search([FromQuery] string? keyword, [FromQuery] DomainLogLevel? level,
        [FromQuery] Guid? sourceId, [FromQuery] DateTime? from, [FromQuery] DateTime? to)
        => Ok(await Mediator.Send(new SearchLogsQuery(keyword, level, sourceId, from, to)));

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateLogEntryCommand command)
    {
        var id = await Mediator.Send(command);
        return CreatedAtAction(nameof(GetById), new { id }, new { id });
    }

    [HttpPost("bulk-import")]
    public async Task<IActionResult> BulkImport([FromQuery] Guid logSourceId, [FromQuery] string format, IFormFile file)
    {
        var count = await Mediator.Send(new BulkImportLogsCommand(logSourceId, file.OpenReadStream(), format));
        return Ok(new { imported = count });
    }

    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> Delete(Guid id)
    {
        await Mediator.Send(new DeleteLogEntryCommand(id));
        return NoContent();
    }
}
