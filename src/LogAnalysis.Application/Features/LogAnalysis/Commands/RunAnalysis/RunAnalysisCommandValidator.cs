using FluentValidation;
namespace LogAnalysis.Application.Features.LogAnalysis.Commands.RunAnalysis;
public class RunAnalysisCommandValidator : AbstractValidator<RunAnalysisCommand>
{
    public RunAnalysisCommandValidator()
    {
        RuleFor(x => x.LogSourceId).NotEmpty();
        RuleFor(x => x.From).LessThan(x => x.To).WithMessage("'From' must be before 'To'.");
    }
}
