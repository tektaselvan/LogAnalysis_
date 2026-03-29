using LogAnalysis.Domain.Enums;
using MediatR;
namespace LogAnalysis.Application.Features.LogSources.Commands.CreateLogSource;
public record CreateLogSourceCommand(string Name, string Description, LogSourceType Type, string ConnectionString) : IRequest<Guid>;
