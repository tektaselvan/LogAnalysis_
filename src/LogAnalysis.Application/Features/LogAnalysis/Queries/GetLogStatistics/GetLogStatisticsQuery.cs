using MediatR;
namespace LogAnalysis.Application.Features.LogAnalysis.Queries.GetLogStatistics;
public record GetLogStatisticsQuery(Guid LogSourceId, DateTime From, DateTime To) : IRequest<LogStatisticsDto>;
