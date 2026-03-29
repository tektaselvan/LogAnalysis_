using System;
using FluentAssertions;
using LogAnalysis.Domain.Entities;
using LogAnalysis.Domain.Enums;
using Xunit;

namespace LogAnalysis.Domain.Tests.Entities;

public class LogEntryTests
{
    [Fact]
    public void Create_ShouldSetProperties_Correctly()
    {
        var sourceId = Guid.NewGuid();
        var timestamp = DateTime.UtcNow;
        var entry = LogEntry.Create("Test error", LogLevel.Error, "api", sourceId, timestamp, "127.0.0.1", "/api/test", 500);

        entry.Message.Should().Be("Test error");
        entry.Level.Should().Be(LogLevel.Error);
        entry.Source.Should().Be("api");
        entry.LogSourceId.Should().Be(sourceId);
        entry.Timestamp.Should().Be(timestamp);
        entry.IpAddress.Should().Be("127.0.0.1");
        entry.StatusCode.Should().Be(500);
    }

    [Fact]
    public void Create_ShouldRaiseDomainEvent()
    {
        var entry = LogEntry.Create("msg", LogLevel.Error, "src", Guid.NewGuid(), DateTime.UtcNow);
        entry.DomainEvents.Should().HaveCount(1);
    }

    [Theory]
    [InlineData(LogLevel.Error, true)]
    [InlineData(LogLevel.Fatal, true)]
    [InlineData(LogLevel.Warning, false)]
    [InlineData(LogLevel.Info, false)]
    public void IsError_ShouldReturnCorrectValue(LogLevel level, bool expected)
    {
        var entry = LogEntry.Create("msg", level, "src", Guid.NewGuid(), DateTime.UtcNow);
        entry.IsError().Should().Be(expected);
    }
}
