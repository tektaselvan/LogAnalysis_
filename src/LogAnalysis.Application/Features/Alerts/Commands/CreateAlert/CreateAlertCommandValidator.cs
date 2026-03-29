using FluentValidation;
namespace LogAnalysis.Application.Features.Alerts.Commands.CreateAlert;
public class CreateAlertCommandValidator : AbstractValidator<CreateAlertCommand>
{
    public CreateAlertCommandValidator()
    {
        RuleFor(x => x.Name).NotEmpty().MaximumLength(200);
        RuleFor(x => x.Pattern).NotEmpty();
        RuleFor(x => x.ThresholdCount).GreaterThan(0);
        RuleFor(x => x.TimeWindowMinutes).GreaterThan(0);
    }
}
