using MediatR;
namespace LogAnalysis.Application.Features.LogAnalysis.Queries.GetErrorSummary;
public record GetErrorSummaryQuery(Guid LogSourceId, DateTime From, DateTime To) : IRequest<ErrorSummaryDto>;
