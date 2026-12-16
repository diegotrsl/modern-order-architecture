using OrderSystem.Api.Domain.ValueObjects;

namespace OrderSystem.Api.Domain.Entities;

public class OrderItem
{
    public Guid Id { get; private set; }
    public string ProductName { get; private set; }
    public int Quantity { get; private set; }
    public Price UnitPrice { get; private set; }

    public Money Total => UnitPrice.Value * Quantity;

    public OrderItem(string productName, int quantity, Price unitPrice)
    {
        if (string.IsNullOrWhiteSpace(productName))
            throw new ArgumentException("Product name is required.", nameof(productName));

        if (quantity <= 0)
            throw new ArgumentException("Quantity must be greater than zero.", nameof(quantity));

        ArgumentNullException.ThrowIfNull(unitPrice);

        Id = Guid.NewGuid();
        ProductName = productName;
        Quantity = quantity;
        UnitPrice = unitPrice;
    }
}
