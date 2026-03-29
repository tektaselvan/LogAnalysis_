using LogAnalysis.Domain.Common;

namespace LogAnalysis.Domain.Entities;

public class LogAnalysisResult : BaseEntity
{
    public Guid LogSourceId { get; private set; }
    public DateTime AnalysedFrom { get; private set; }
    public DateTime AnalysedTo { get; private set; }
    public int TotalCount { get; private set; }
    public int ErrorCount { get; private set; }
    public int WarningCount { get; private set; }
    public double AverageResponseTimeMs { get; private set; }
    public List<string> TopErrors { get; private set; } = new();
    public List<string> Anomalies { get; private set; } = new();

    private LogAnalysisResult() { }

    public static LogAnalysisResult Create(Guid logSourceId, DateTime from, DateTime to,
        int total, int errors, int warnings, double avgResponse, List<string> topErrors, List<string> anomalies)
        => new() { LogSourceId = logSourceId, AnalysedFrom = from, AnalysedTo = to,
                   TotalCount = total, ErrorCount = errors, WarningCount = warnings,
                   AverageResponseTimeMs = avgResponse, TopErrors = topErrors, Anomalies = anomalies };
}
