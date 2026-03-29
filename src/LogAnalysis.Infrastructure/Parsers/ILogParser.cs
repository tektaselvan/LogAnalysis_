using LogAnalysis.Domain.Entities;
namespace LogAnalysis.Infrastructure.Parsers;
public interface ILogParser
{
    string Format { get; }
    Task<IEnumerable<LogEntry>> ParseAsync(Stream stream, Guid logSourceId, CancellationToken ct = default);
}
