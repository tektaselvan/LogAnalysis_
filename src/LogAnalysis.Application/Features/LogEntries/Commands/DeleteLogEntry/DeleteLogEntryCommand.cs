using MediatR;
namespace LogAnalysis.Application.Features.LogEntries.Commands.DeleteLogEntry;
public record DeleteLogEntryCommand(Guid Id) : IRequest;
