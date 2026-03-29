using LogAnalysis.Domain.Enums;
namespace LogAnalysis.Application.Features.LogSources.Queries.GetLogSources;
public record LogSourceDto(Guid Id, string Name, string Description, LogSourceType Type, bool IsActive, DateTime? LastIngestionAt);
