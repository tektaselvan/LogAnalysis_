using LogAnalysis.Application.Common.Exceptions;
using LogAnalysis.Application.Interfaces.Repositories;
using MediatR;
namespace LogAnalysis.Application.Features.LogSources.Commands.UpdateLogSource;
public class UpdateLogSourceCommandHandler(ILogSourceRepository repository) : IRequestHandler<UpdateLogSourceCommand>
{
    public async Task Handle(UpdateLogSourceCommand request, CancellationToken ct)
    {
        var source = await repository.GetByIdAsync(request.Id, ct)
            ?? throw new NotFoundException(nameof(Domain.Entities.LogSource), request.Id);
        if (!request.IsActive) source.Deactivate();
        await repository.UpdateAsync(source, ct);
    }
}
