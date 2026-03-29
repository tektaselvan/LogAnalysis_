namespace LogAnalysis.Application.Features.LogAnalysis.Queries.GetLogStatistics;
public record LogStatisticsDto(
    int TotalCount, int ErrorCount, int WarningCount, int InfoCount,
    double ErrorRate, double AverageResponseTimeMs, DateTime From, DateTime To);
