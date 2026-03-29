using LogAnalysis.Application.Common.Exceptions;
using LogAnalysis.Application.Features.LogEntries.Queries.GetLogEntries;
using LogAnalysis.Application.Interfaces.Repositories;
using MediatR;

namespace LogAnalysis.Application.Features.LogEntries.Queries.GetLogEntryById;

public class GetLogEntryByIdQueryHandler(ILogEntryRepository repository)
    : IRequestHandler<GetLogEntryByIdQuery, LogEntryDto>
{
    public async Task<LogEntryDto> Handle(GetLogEntryByIdQuery request, CancellationToken ct)
    {
        var e = await repository.GetByIdAsync(request.Id, ct)
            ?? throw new NotFoundException(nameof(Domain.Entities.LogEntry), request.Id);
        return new LogEntryDto(e.Id, e.Message, e.Level, e.Source,
            e.IpAddress, e.RequestPath, e.StatusCode, e.ResponseTimeMs, e.Timestamp, e.LogSourceId);
    }
}
