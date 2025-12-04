using FluentAssertions;
using PaymentEngine.Domain.Entities;
using Xunit;

namespace PaymentEngine.Unit.Tests.Domain;

public class AccountTests
{
    [Fact]
    public void Credit_ShouldIncreaseAvailableBalance()
    {
        // Arrange
        var account = new Account(Guid.NewGuid(), Guid.NewGuid(), 0);
        var initialBalance = account.AvailableBalance;
        var amount = 100m;

        // Act
        account.Credit(amount);

        // Assert
        account.AvailableBalance.Should().Be(initialBalance + amount);
    }

    [Fact]
    public void Credit_WithNegativeAmount_ShouldThrowException()
    {
        // Arrange
        var account = new Account(Guid.NewGuid(), Guid.NewGuid(), 0);

        // Act & Assert
        Assert.Throws<ArgumentException>(() => account.Credit(-100m));
    }

    [Fact]
    public void Debit_WithSufficientBalance_ShouldDecreaseAvailableBalance()
    {
        // Arrange
        var account = new Account(Guid.NewGuid(), Guid.NewGuid(), 0);
        account.Credit(200m);
        var initialBalance = account.AvailableBalance;
        var amount = 100m;

        // Act
        account.Debit(amount);

        // Assert
        account.AvailableBalance.Should().Be(initialBalance - amount);
    }

    [Fact]
    public void Reserve_ShouldMoveAmountFromAvailableToReserved()
    {
        // Arrange
        var account = new Account(Guid.NewGuid(), Guid.NewGuid(), 0);
        account.Credit(200m);
        var initialAvailable = account.AvailableBalance;
        var initialReserved = account.ReservedBalance;
        var amount = 100m;

        // Act
        account.Reserve(amount);

        // Assert
        account.AvailableBalance.Should().Be(initialAvailable - amount);
        account.ReservedBalance.Should().Be(initialReserved + amount);
    }

    [Fact]
    public void Capture_ShouldDecreaseReservedBalance()
    {
        // Arrange
        var account = new Account(Guid.NewGuid(), Guid.NewGuid(), 0);
        account.Credit(200m);
        account.Reserve(100m);
        var initialReserved = account.ReservedBalance;
        var amount = 50m;

        // Act
        account.Capture(amount);

        // Assert
        account.ReservedBalance.Should().Be(initialReserved - amount);
    }
}

