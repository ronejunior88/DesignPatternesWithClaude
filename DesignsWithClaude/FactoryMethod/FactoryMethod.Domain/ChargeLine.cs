namespace FactoryMethod.Domain;

public sealed class ChargeLine
{
    public Guid Id { get; private set; } = Guid.NewGuid();
    public Guid StayId { get; private set; }
    public ChargeType Type { get; private set; }
    public string Description { get; private set; } = null!;
    public int Quantity { get; private set; }
    public decimal UnitPrice { get; private set; }
    public decimal Total { get; private set; }
    public DateTimeOffset OccurredAt { get; private set; }
    public string Responsible { get; private set; } = null!;
    public Guid? ProductId { get; private set; }

    private ChargeLine() { }

    public ChargeLine(
        Guid stayId,
        ChargeType type,
        string description,
        int quantity,
        decimal unitPrice,
        DateTimeOffset occurredAt,
        string responsible,
        Guid? productId = null)
    {
        if (stayId == Guid.Empty)
        {
            throw new ArgumentException("The stay is required.", nameof(stayId));
        }

        if (string.IsNullOrWhiteSpace(description))
        {
            throw new ArgumentException("The charge description is required.", nameof(description));
        }

        if (quantity <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(quantity), "Quantity must be greater than zero.");
        }

        if (unitPrice < 0)
        {
            throw new ArgumentOutOfRangeException(nameof(unitPrice), "The unit price cannot be negative.");
        }

        if (string.IsNullOrWhiteSpace(responsible))
        {
            throw new ArgumentException("The responsible employee is required.", nameof(responsible));
        }

        StayId = stayId;
        Type = type;
        Description = description.Trim();
        Quantity = quantity;
        UnitPrice = unitPrice;
        Total = checked(unitPrice * quantity);
        OccurredAt = occurredAt;
        Responsible = responsible.Trim();
        ProductId = productId;
    }
}
