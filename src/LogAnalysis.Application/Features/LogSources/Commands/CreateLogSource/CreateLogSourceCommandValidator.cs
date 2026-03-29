using FluentValidation;
namespace LogAnalysis.Application.Features.LogSources.Commands.CreateLogSource;
public class CreateLogSourceCommandValidator : AbstractValidator<CreateLogSourceCommand>
{
    public CreateLogSourceCommandValidator()
    {
        RuleFor(x => x.Name).NotEmpty().MaximumLength(200);
        RuleFor(x => x.ConnectionString).NotEmpty();
    }
}
