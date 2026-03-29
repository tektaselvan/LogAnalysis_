namespace LogAnalysis.Domain.Exceptions;
public class LogSourceNotFoundException : DomainException
{
    public LogSourceNotFoundException(Guid id) : base($"LogSource with id '{id}' was not found.") { }
}
