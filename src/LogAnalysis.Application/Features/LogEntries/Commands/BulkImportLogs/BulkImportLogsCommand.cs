using MediatR;

namespace LogAnalysis.Application.Features.LogEntries.Commands.BulkImportLogs;

public record BulkImportLogsCommand(Guid LogSourceId, Stream FileStream, string Format) : IRequest<int>;
