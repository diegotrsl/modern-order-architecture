namespace OrderSystem.Api.Domain.ValueObjects;

/// <summary>
/// The price of a product in the Ordering context. Wraps <see cref="Money"/> and adds the rule
/// that a price can never be negative.
/// </summary>
public sealed record Price
{
    public Money Value { get; }

    public Price(Money value)
    {
        ArgumentNullException.ThrowIfNull(value);

        if (value.Amount < 0)
            throw new ArgumentException("Price cannot be negative.", nameof(value));

        Value = value;
    }

    public Price(decimal amount, string currency) : this(new Money(amount, currency)) { }

    public override string ToString() => Value.ToString();
}
