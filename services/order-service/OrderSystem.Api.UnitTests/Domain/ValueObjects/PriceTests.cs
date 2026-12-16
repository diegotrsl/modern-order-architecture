using OrderSystem.Api.Domain.ValueObjects;

namespace OrderSystem.Api.UnitTests.Domain.ValueObjects;

public class PriceTests
{
    [Fact]
    public void Constructor_RejectsNegativeAmount()
    {
        Assert.Throws<ArgumentException>(() => new Price(-0.01m, "BRL"));
    }

    [Fact]
    public void Constructor_AllowsZero()
    {
        var price = new Price(0m, "BRL");

        Assert.Equal(Money.Zero("BRL"), price.Value);
    }
}
