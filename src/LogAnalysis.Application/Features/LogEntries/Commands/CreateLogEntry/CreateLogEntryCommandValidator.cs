using FluentValidation;

namespace LogAnalysis.Application.Features.LogEntries.Commands.CreateLogEntry;

public class CreateLogEntryCommandValidator : AbstractValidator<CreateLogEntryCommand>
{
    public CreateLogEntryCommandValidator()
    {
        RuleFor(x => x.Message).NotEmpty().MaximumLength(4000);
        RuleFor(x => x.Source).NotEmpty().MaximumLength(500);
        RuleFor(x => x.LogSourceId).NotEmpty();
        RuleFor(x => x.Timestamp).LessThanOrEqualTo(DateTime.UtcNow.AddMinutes(1));
    }
}
