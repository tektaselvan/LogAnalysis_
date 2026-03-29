using LogAnalysis.Application.Interfaces.Repositories;
using LogAnalysis.Domain.Entities;
using MediatR;
namespace LogAnalysis.Application.Features.LogSources.Commands.CreateLogSource;
public class CreateLogSourceCommandHandler(ILogSourceRepository repository) : IRequestHandler<CreateLogSourceCommand, Guid>
{
    public async Task<Guid> Handle(CreateLogSourceCommand request, CancellationToken ct)
    {
        var source = LogSource.Create(request.Name, request.Description, request.Type, request.ConnectionString);
        await repository.AddAsync(source, ct);
        return source.Id;
    }
}
