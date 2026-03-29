using LogAnalysis.Domain.Common;
using LogAnalysis.Domain.Enums;

namespace LogAnalysis.Domain.Entities;

public class LogSource : BaseEntity
{
    public string Name { get; private set; } = string.Empty;
    public string Description { get; private set; } = string.Empty;
    public LogSourceType Type { get; private set; }
    public string ConnectionString { get; private set; } = string.Empty;
    public bool IsActive { get; private set; } = true;
    public DateTime? LastIngestionAt { get; private set; }

    private LogSource() { }

    public static LogSource Create(string name, string description, LogSourceType type, string connectionString)
        => new() { Name = name, Description = description, Type = type, ConnectionString = connectionString };

    public void MarkIngested() { LastIngestionAt = DateTime.UtcNow; SetUpdatedAt(); }
    public void Deactivate() { IsActive = false; SetUpdatedAt(); }
}
