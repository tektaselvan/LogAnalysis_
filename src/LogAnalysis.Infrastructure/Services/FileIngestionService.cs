using LogAnalysis.Application.Interfaces.Services;

namespace LogAnalysis.Infrastructure.Services;

public class FileIngestionService : IFileIngestionService
{
    public Task<int> IngestAsync(Guid logSourceId, CancellationToken ct = default)
    {
        // Gerçek implementasyon: dosya sisteminden log okuma
        // Şimdilik placeholder
        return Task.FromResult(0);
    }
}
