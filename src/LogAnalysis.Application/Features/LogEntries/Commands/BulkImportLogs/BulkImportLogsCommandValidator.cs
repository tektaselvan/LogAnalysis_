using FluentValidation;

namespace LogAnalysis.Application.Features.LogEntries.Commands.BulkImportLogs;

public class BulkImportLogsCommandValidator : AbstractValidator<BulkImportLogsCommand>
{
    private static readonly string[] AllowedFormats = ["nginx", "apache", "iis", "json", "serilog"];

    public BulkImportLogsCommandValidator()
    {
        RuleFor(x => x.LogSourceId).NotEmpty();
        RuleFor(x => x.FileStream).NotNull();
        RuleFor(x => x.Format).NotEmpty().Must(f => AllowedFormats.Contains(f.ToLower()))
            .WithMessage($"Format must be one of: {string.Join(", ", AllowedFormats)}");
    }
}
