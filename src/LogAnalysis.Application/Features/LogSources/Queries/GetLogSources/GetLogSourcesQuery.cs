using MediatR;
namespace LogAnalysis.Application.Features.LogSources.Queries.GetLogSources;
public record GetLogSourcesQuery : IRequest<IEnumerable<LogSourceDto>>;
