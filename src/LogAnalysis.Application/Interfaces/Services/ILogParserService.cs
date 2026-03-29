using LogAnalysis.Domain.Entities;

namespace LogAnalysis.Application.Interfaces.Services;

public interface ILogParserService
{
    Task<IEnumerable<LogEntry>> ParseAsync(Stream stream, Guid logSourceId, string format, CancellationToken ct = default);
    bool CanParse(string format);
}
