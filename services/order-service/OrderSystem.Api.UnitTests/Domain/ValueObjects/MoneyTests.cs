using OrderSystem.Api.Domain.ValueObjects;

namespace OrderSystem.Api.UnitTests.Domain.ValueObjects;

public class MoneyTests
{
    [Fact]
    public void Constructor_AllowsNegativeAmount()
    {
        var money = new Money(-10m, "BRL");

        Assert.Equal(-10m, money.Amount);
    }

    [Fact]
    public void Constructor_NormalizesCurrencyToUpperCase()
    {
        var money = new Money(10m, "brl");

        Assert.Equal("BRL", money.Currency);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("BR")]
    [InlineData("BRLX")]
    [InlineData("B1L")]
    public void Constructor_RejectsInvalidCurrency(string? currency)
    {
        Assert.Throws<ArgumentException>(() => new Money(10m, currency!));
    }

    [Fact]
    public void Equality_IsBasedOnValues()
    {
        Assert.Equal(new Money(10.0m, "BRL"), new Money(10.00m, "brl"));
        Assert.NotEqual(new Money(10m, "BRL"), new Money(10m, "USD"));
    }

    [Fact]
    public void Arithmetic_ReturnsNewInstancesWithExpectedAmounts()
    {
        var ten = new Money(10m, "BRL");
        var three = new Money(3m, "BRL");

        Assert.Equal(new Money(13m, "BRL"), ten + three);
        Assert.Equal(new Money(-7m, "BRL"), three - ten);
        Assert.Equal(new Money(30m, "BRL"), ten * 3);
        Assert.Equal(new Money(10m, "BRL"), ten);
    }

    [Fact]
    public void Add_WithDifferentCurrencies_Throws()
    {
        var brl = new Money(10m, "BRL");
        var usd = new Money(10m, "USD");

        Assert.Throws<InvalidOperationException>(() => brl + usd);
        Assert.Throws<InvalidOperationException>(() => brl - usd);
    }
}
