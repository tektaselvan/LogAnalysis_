using LogAnalysis.Application.Features.LogEntries.Queries.GetLogEntries;
using MediatR;
namespace LogAnalysis.Application.Features.LogEntries.Queries.GetLogEntryById;
public record GetLogEntryByIdQuery(Guid Id) : IRequest<LogEntryDto>;
