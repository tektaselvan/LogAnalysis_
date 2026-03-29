namespace LogAnalysis.Application.Features.LogAnalysis.Queries.GetAnalysisResult;
public record AnalysisResultDto(Guid Id, Guid LogSourceId, DateTime From, DateTime To,
    int TotalCount, int ErrorCount, int WarningCount, double AverageResponseTimeMs,
    IEnumerable<string> TopErrors, IEnumerable<string> Anomalies);
