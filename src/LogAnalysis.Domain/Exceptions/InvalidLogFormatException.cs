namespace LogAnalysis.Domain.Exceptions;
public class InvalidLogFormatException : DomainException
{
    public InvalidLogFormatException(string format) : base($"Log format '{format}' is invalid or unsupported.") { }
}
