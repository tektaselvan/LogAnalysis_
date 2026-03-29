using MediatR;
namespace LogAnalysis.Application.Features.LogSources.Commands.UpdateLogSource;
public record UpdateLogSourceCommand(Guid Id, bool IsActive) : IRequest;
