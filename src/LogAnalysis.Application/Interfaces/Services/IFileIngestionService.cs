using LogAnalysis.Domain.Entities;

namespace LogAnalysis.Application.Interfaces.Services;

public interface IFileIngestionService
{
    Task<int> IngestAsync(Guid logSourceId, CancellationToken ct = default);
}
