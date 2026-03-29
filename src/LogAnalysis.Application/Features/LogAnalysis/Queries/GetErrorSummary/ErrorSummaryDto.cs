namespace LogAnalysis.Application.Features.LogAnalysis.Queries.GetErrorSummary;
public record ErrorSummaryDto(IEnumerable<ErrorGroupDto> TopErrors, int TotalErrors);
public record ErrorGroupDto(string Message, int Count, DateTime LastOccurrence);
