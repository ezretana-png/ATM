using ATM.Domain.ValueObjects;
using System;
using Xunit;

namespace ATM.Domain.Tests;

public class MoneyTests
{
    [Fact]
    public void Create_WithNegativeAmount_ThrowsArgumentException()
    {
        // Act & Assert
        Assert.Throws<ArgumentException>(() => Money.Create(-10m));
    }

    [Fact]
    public void Create_ShouldRoundToTwoDecimals()
    {
        // Act
        var money = Money.Create(10.555m);

        // Assert
        Assert.Equal(10.56m, money.Amount); // MidpointRounding.ToEven
    }

    [Fact]
    public void AddOperator_ShouldAddAmountsCorrectly()
    {
        // Arrange
        var money1 = Money.Create(10.50m);
        var money2 = Money.Create(5.25m);

        // Act
        var result = money1 + money2;

        // Assert
        Assert.Equal(15.75m, result.Amount);
    }
}