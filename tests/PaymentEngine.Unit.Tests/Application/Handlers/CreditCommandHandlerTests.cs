using FluentAssertions;
using Moq;
using PaymentEngine.Application.Common.Interfaces;
using PaymentEngine.Application.Transactions.Commands;
using PaymentEngine.Application.Transactions.Handlers;
using PaymentEngine.Domain.Repositories;
using Xunit;

namespace PaymentEngine.Unit.Tests.Application.Handlers;

public class CreditCommandHandlerTests
{
    private readonly Mock<IAccountRepository> _accountRepositoryMock;
    private readonly Mock<ITransactionRepository> _transactionRepositoryMock;
    private readonly Mock<IIdempotencyService> _idempotencyServiceMock;
    private readonly Mock<ILockService> _lockServiceMock;
    private readonly Mock<IEventPublisher> _eventPublisherMock;

    public CreditCommandHandlerTests()
    {
        _accountRepositoryMock = new Mock<IAccountRepository>();
        _transactionRepositoryMock = new Mock<ITransactionRepository>();
        _idempotencyServiceMock = new Mock<IIdempotencyService>();
        _lockServiceMock = new Mock<ILockService>();
        _eventPublisherMock = new Mock<IEventPublisher>();
    }

    [Fact]
    public async Task Handle_WhenNotImplemented_ShouldReturnFailure()
    {
        // Arrange
        var handler = new CreditCommandHandler(
            _accountRepositoryMock.Object,
            _transactionRepositoryMock.Object,
            _idempotencyServiceMock.Object,
            _lockServiceMock.Object,
            _eventPublisherMock.Object);

        var command = new CreditCommand
        {
            AccountId = Guid.NewGuid(),
            ReferenceId = "REF-001",
            Amount = 100m
        };

        // Act
        var result = await handler.Handle(command, CancellationToken.None);

        // Assert
        result.IsFailure.Should().BeTrue();
        result.ErrorMessage.Should().Be("Not implemented yet");
    }
}

