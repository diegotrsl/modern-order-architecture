using OrderSystem.Api.Domain.Entities;
using OrderSystem.Api.Domain.ValueObjects;

namespace OrderSystem.Api.UnitTests.Domain.Entities;

public class OrderItemTests
{
    private static readonly Price TenReais = new(10m, "BRL");

    [Fact]
    public void Total_IsUnitPriceTimesQuantity()
    {
        var item = new OrderItem("Keyboard", 3, TenReais);

        Assert.Equal(new Money(30m, "BRL"), item.Total);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    public void Constructor_RejectsNonPositiveQuantity(int quantity)
    {
        Assert.Throws<ArgumentException>(() => new OrderItem("Keyboard", quantity, TenReais));
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    public void Constructor_RejectsBlankProductName(string productName)
    {
        Assert.Throws<ArgumentException>(() => new OrderItem(productName, 1, TenReais));
    }
}
