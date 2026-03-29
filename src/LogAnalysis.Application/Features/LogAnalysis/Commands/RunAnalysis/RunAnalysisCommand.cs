using MediatR;
namespace LogAnalysis.Application.Features.LogAnalysis.Commands.RunAnalysis;
public record RunAnalysisCommand(Guid LogSourceId, DateTime From, DateTime To) : IRequest<Guid>;
