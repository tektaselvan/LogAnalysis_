using System.Text.RegularExpressions;
namespace LogAnalysis.Domain.ValueObjects;
public record LogPattern(string Pattern)
{
    public bool IsMatch(string input) => Regex.IsMatch(input, Pattern, RegexOptions.IgnoreCase);
    public override string ToString() => Pattern;
}
