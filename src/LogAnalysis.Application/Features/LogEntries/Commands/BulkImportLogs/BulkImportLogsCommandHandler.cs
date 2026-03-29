using LogAnalysis.Application.Interfaces.Repositories;
using LogAnalysis.Application.Interfaces.Services;
using MediatR;

namespace LogAnalysis.Application.Features.LogEntries.Commands.BulkImportLogs;

public class BulkImportLogsCommandHandler(ILogParserService parser, ILogEntryRepository repository)
    : IRequestHandler<BulkImportLogsCommand, int>
{
    public async Task<int> Handle(BulkImportLogsCommand request, CancellationToken ct)
    {
        var entries = await parser.ParseAsync(request.FileStream, request.LogSourceId, request.Format, ct);
        var list = entries.ToList();
        await repository.AddRangeAsync(list, ct);
        return list.Count;
    }
}
