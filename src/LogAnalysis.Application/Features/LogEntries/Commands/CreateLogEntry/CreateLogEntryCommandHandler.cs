using LogAnalysis.Application.Interfaces.Repositories;
using LogAnalysis.Domain.Entities;
using MediatR;

namespace LogAnalysis.Application.Features.LogEntries.Commands.CreateLogEntry;

public class CreateLogEntryCommandHandler(ILogEntryRepository repository)
    : IRequestHandler<CreateLogEntryCommand, Guid>
{
    public async Task<Guid> Handle(CreateLogEntryCommand request, CancellationToken ct)
    {
        var entry = LogEntry.Create(request.Message, request.Level, request.Source,
            request.LogSourceId, request.Timestamp, request.IpAddress,
            request.RequestPath, request.StatusCode, request.ResponseTimeMs, request.StackTrace);

        await repository.AddAsync(entry, ct);
        return entry.Id;
    }
}
