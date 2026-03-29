using LogAnalysis.Domain.Common;
using LogAnalysis.Domain.Enums;
namespace LogAnalysis.Domain.Events;
public record LogEntryCreatedEvent(Guid LogEntryId, LogLevel Level, DateTime Timestamp) : IDomainEvent;
