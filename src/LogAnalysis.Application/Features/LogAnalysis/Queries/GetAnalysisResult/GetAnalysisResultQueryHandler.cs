using LogAnalysis.Application.Common.Exceptions;
using LogAnalysis.Application.Common.Interfaces;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace LogAnalysis.Application.Features.LogAnalysis.Queries.GetAnalysisResult;

public class GetAnalysisResultQueryHandler(IApplicationDbContext context)
    : IRequestHandler<GetAnalysisResultQuery, AnalysisResultDto>
{
    public async Task<AnalysisResultDto> Handle(GetAnalysisResultQuery request, CancellationToken ct)
    {
        var r = await context.LogAnalysisResults.FirstOrDefaultAsync(x => x.Id == request.ResultId, ct)
            ?? throw new NotFoundException("LogAnalysisResult", request.ResultId);
        return new AnalysisResultDto(r.Id, r.LogSourceId, r.AnalysedFrom, r.AnalysedTo,
            r.TotalCount, r.ErrorCount, r.WarningCount, r.AverageResponseTimeMs, r.TopErrors, r.Anomalies);
    }
}
