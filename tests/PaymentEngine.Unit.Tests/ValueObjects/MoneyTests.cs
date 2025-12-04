using FluentAssertions;
using PaymentEngine.Domain.ValueObjects;
using Xunit;

namespace PaymentEngine.Unit.Tests.ValueObjects;

public class MoneyTests
{
    [Fact]
    public void Money_WithValidAmount_ShouldCreateSuccessfully()
    {
        // Act
        var money = new Money(100m, "BRL");

        // Assert
        money.Amount.Should().Be(100m);
        money.Currency.Should().Be("BRL");
    }

    [Fact]
    public void Money_WithNegativeAmount_ShouldThrowException()
    {
        // Act & Assert
        Assert.Throws<ArgumentException>(() => new Money(-100m, "BRL"));
    }

    [Fact]
    public void Money_Addition_ShouldWorkCorrectly()
    {
        // Arrange
        var money1 = new Money(100m, "BRL");
        var money2 = new Money(50m, "BRL");

        // Act
        var result = money1 + money2;

        // Assert
        result.Amount.Should().Be(150m);
        result.Currency.Should().Be("BRL");
    }

    [Fact]
    public void Money_Subtraction_ShouldWorkCorrectly()
    {
        // Arrange
        var money1 = new Money(100m, "BRL");
        var money2 = new Money(30m, "BRL");

        // Act
        var result = money1 - money2;

        // Assert
        result.Amount.Should().Be(70m);
        result.Currency.Should().Be("BRL");
    }
}

