using CityBike.Core;
using Xunit;

namespace CityBike.Tests;

public class PriceCalculatorTests
{
    //Arrange
    private readonly PriceCalculator _calculator = new();

    [Fact]
    public void Calculate_18Minutes_Returns55()
    {
        //Act
        decimal price = _calculator.Calculate(18 * 60);

        //Assert
        Assert.Equal(55m, price);
    }


    [Fact]
    public void Calculate_0Seconds_ReturnsUnlockFee10()
    {
        // Arrange
        int seconds = 0;

        // Act
        decimal price = _calculator.Calculate(seconds);

        // Assert
        Assert.Equal(10m, price);
    }

    [Fact]
    public void Calculate_100Minutes_ReturnsMaxPrice250()
    {
        // Arrange
        int seconds = 100 * 60;

        // Act
        decimal price = _calculator.Calculate(seconds);

        // Assert
        Assert.Equal(250m, price);
    }

    [Fact]
    public void Calculate_61Seconds_Returns15()
    {
        // Arrange
        int seconds = 61;

        // Act
        decimal price = _calculator.Calculate(seconds);

        // Assert
        Assert.Equal(15m, price);
    }

    [Fact]
    public void Calculate_NegativeSeconds_ThrowsArgumentOutOfRangeException()
    {
        // Arrange
        int seconds = -1;

        // Act & Assert
        Assert.Throws<ArgumentOutOfRangeException>(
            () => _calculator.Calculate(seconds));
    }

    // Med Theory och InlineData kan vi testa flera olika värden i samma testmetod.
    [Theory]
    [InlineData(0, 10.0)]
    [InlineData(1, 12.5)]
    [InlineData(59, 12.5)]
    [InlineData(60, 12.5)]
    [InlineData(61, 15.0)]
    [InlineData(120, 15.0)]
    [InlineData(121, 17.5)]
    [InlineData(5760, 250.0)]
    [InlineData(5761, 250.0)]
    public void Calculate_BoundaryValues_ReturnsExpectedPrice(
    int seconds, double expectedPrice)
    {
        // Act
        decimal price = _calculator.Calculate(seconds);

        // Assert
        Assert.Equal((decimal)expectedPrice, price);
    }

    [Fact]
    public void Calculate_MaxIntSeconds_ReturnsMaxPrice250()
    {
        // Arrange
        int seconds = int.MaxValue;

        // Act
        decimal price = _calculator.Calculate(seconds);

        // Assert
        Assert.Equal(250m, price);
    }
}