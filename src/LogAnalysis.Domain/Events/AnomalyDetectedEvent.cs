using LogAnalysis.Domain.Common;
namespace LogAnalysis.Domain.Events;
public record AnomalyDetectedEvent(Guid LogSourceId, string Description, DateTime DetectedAt) : IDomainEvent;
