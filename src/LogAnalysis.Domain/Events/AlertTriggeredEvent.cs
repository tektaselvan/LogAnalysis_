using LogAnalysis.Domain.Common;
using LogAnalysis.Domain.Enums;
namespace LogAnalysis.Domain.Events;
public record AlertTriggeredEvent(Guid AlertId, string AlertName, AlertSeverity Severity) : IDomainEvent;
