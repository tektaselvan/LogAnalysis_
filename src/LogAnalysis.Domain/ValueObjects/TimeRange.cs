namespace LogAnalysis.Domain.ValueObjects;
public record TimeRange(DateTime From, DateTime To)
{
    public TimeSpan Duration => To - From;
    public bool Contains(DateTime dt) => dt >= From && dt <= To;
    public bool IsValid() => From < To;
}
