using LogAnalysis.Application.Common.Exceptions;
using LogAnalysis.Application.Interfaces.Repositories;
using MediatR;

namespace LogAnalysis.Application.Features.LogEntries.Commands.DeleteLogEntry;

public class DeleteLogEntryCommandHandler(ILogEntryRepository repository)
    : IRequestHandler<DeleteLogEntryCommand>
{
    public async Task Handle(DeleteLogEntryCommand request, CancellationToken ct)
    {
        var entry = await repository.GetByIdAsync(request.Id, ct)
            ?? throw new NotFoundException(nameof(Domain.Entities.LogEntry), request.Id);
        await repository.DeleteAsync(request.Id, ct);
    }
}
