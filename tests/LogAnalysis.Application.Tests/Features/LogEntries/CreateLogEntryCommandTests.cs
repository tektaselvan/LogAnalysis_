using System;
using System.Threading;
using System.Threading.Tasks;
using FluentAssertions;
using LogAnalysis.Application.Features.LogEntries.Commands.CreateLogEntry;
using LogAnalysis.Application.Interfaces.Repositories;
using LogAnalysis.Domain.Entities;
using LogAnalysis.Domain.Enums;
using Moq;
using Xunit;

namespace LogAnalysis.Application.Tests.Features.LogEntries;

public class CreateLogEntryCommandTests
{
    private readonly Mock<ILogEntryRepository> _repoMock = new();

    [Fact]
    public async Task Handle_ValidCommand_ShouldReturnGuid()
    {
        _repoMock.Setup(r => r.AddAsync(It.IsAny<LogEntry>(), It.IsAny<CancellationToken>()))
                 .Returns(Task.CompletedTask);

        var handler = new CreateLogEntryCommandHandler(_repoMock.Object);
        var command = new CreateLogEntryCommand("Test", LogLevel.Error, "api", Guid.NewGuid(), DateTime.UtcNow, null, null, null, null, null);

        var result = await handler.Handle(command, CancellationToken.None);

        result.Should().NotBe(Guid.Empty);
        _repoMock.Verify(r => r.AddAsync(It.IsAny<LogEntry>(), It.IsAny<CancellationToken>()), Times.Once);
    }
}
