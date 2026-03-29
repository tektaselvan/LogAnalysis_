using MediatR;
namespace LogAnalysis.Application.Features.LogAnalysis.Queries.GetAnalysisResult;
public record GetAnalysisResultQuery(Guid ResultId) : IRequest<AnalysisResultDto>;
