using System;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Text;
using FluentAssertions;
using LogAnalysis.Domain.Enums;
using LogAnalysis.Infrastructure.Parsers;
using Xunit;

namespace LogAnalysis.Infrastructure.Tests.Parsers;

public class JsonLogParserTests
{
    [Fact]
    public async Task ParseAsync_ValidJsonLines_ShouldReturnEntries()
    {
        var logs = """
            {"message":"Started","level":"Information","timestamp":"2024-01-10T10:00:00Z"}
            {"message":"Error occurred","level":"Error","timestamp":"2024-01-10T10:01:00Z"}
            """;
        var stream = new MemoryStream(Encoding.UTF8.GetBytes(logs));
        var parser = new JsonLogParser();

        var entries = (await parser.ParseAsync(stream, Guid.NewGuid())).ToList();

        entries.Should().HaveCount(2);
        entries[0].Level.Should().Be(LogLevel.Info);
        entries[1].Level.Should().Be(LogLevel.Error);
    }
}
