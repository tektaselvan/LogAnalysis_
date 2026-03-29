using LogAnalysis.Domain.Common;
using LogAnalysis.Domain.Enums;

namespace LogAnalysis.Domain.Entities;

public class LogAlert : BaseEntity
{
    public string Name { get; private set; } = string.Empty;
    public string Pattern { get; private set; } = string.Empty;
    public AlertSeverity Severity { get; private set; }
    public int ThresholdCount { get; private set; }
    public int TimeWindowMinutes { get; private set; }
    public bool IsEnabled { get; private set; } = true;
    public DateTime? LastTriggeredAt { get; private set; }

    private LogAlert() { }

    public static LogAlert Create(string name, string pattern, AlertSeverity severity, int thresholdCount, int timeWindowMinutes)
        => new() { Name = name, Pattern = pattern, Severity = severity,
                   ThresholdCount = thresholdCount, TimeWindowMinutes = timeWindowMinutes };

    public void Trigger() { LastTriggeredAt = DateTime.UtcNow; SetUpdatedAt(); }
}
