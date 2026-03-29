using LogAnalysis.Application.Interfaces.Services;
using LogAnalysis.Domain.Entities;
using LogAnalysis.Domain.Exceptions;
using LogAnalysis.Infrastructure.Parsers;

namespace LogAnalysis.Infrastructure.Services;

public class LogParserService(IEnumerable<ILogParser> parsers) : ILogParserService
{
    public async Task<IEnumerable<LogEntry>> ParseAsync(Stream stream, Guid logSourceId, string format, CancellationToken ct = default)
    {
        var parser = parsers.FirstOrDefault(p => p.Format.Equals(format, StringComparison.OrdinalIgnoreCase))
            ?? throw new InvalidLogFormatException(format);
        return await parser.ParseAsync(stream, logSourceId, ct);
    }

    public bool CanParse(string format) => parsers.Any(p => p.Format.Equals(format, StringComparison.OrdinalIgnoreCase));
}
