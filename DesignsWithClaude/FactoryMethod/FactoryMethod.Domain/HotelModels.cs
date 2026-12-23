namespace FactoryMethod.Domain;

public sealed class Room
{
    public Guid Id { get; private set; } = Guid.NewGuid();
    public string Number { get; private set; } = null!;
    public Guid? ActiveStayId { get; private set; }

    private Room() { }

    public Room(string number)
    {
        if (string.IsNullOrWhiteSpace(number))
        {
            throw new ArgumentException("The room number is required.", nameof(number));
        }

        Number = number.Trim();
    }

    public void AssignActiveStay(Guid stayId)
    {
        ActiveStayId = stayId;
    }

    public void ReleaseActiveStay()
    {
        ActiveStayId = null;
    }
}

public sealed class Stay
{
    public Guid Id { get; private set; } = Guid.NewGuid();
    public Guid RoomId { get; private set; }
    public string GuestName { get; private set; } = null!;
    public DateOnly CheckInDate { get; private set; }
    public DateOnly CheckOutDate { get; private set; }
    public bool IsActive { get; private set; } = true;

    private Stay() { }

    public Stay(Guid roomId, string guestName, DateOnly checkInDate)
    {
        if (roomId == Guid.Empty)
        {
            throw new ArgumentException("The room is required.", nameof(roomId));
        }

        if (string.IsNullOrWhiteSpace(guestName))
        {
            throw new ArgumentException("The guest name is required.", nameof(guestName));
        }

        RoomId = roomId;
        GuestName = guestName.Trim();
        CheckInDate = checkInDate;
    }

    public void CheckOut(DateOnly checkOutDate)
    {
        if (checkOutDate <= CheckInDate)
        {
            throw new InvalidOperationException("The check-out date must be after the check-in date.");
        }

        CheckOutDate = checkOutDate;
        IsActive = false;
    }
}

public sealed class Product
{
    public Guid Id { get; private set; } = Guid.NewGuid();
    public string Name { get; private set; } = null!;
    public ConsumptionCategory Category { get; private set; }
    public decimal UnitPrice { get; private set; }

    private Product() { }

    public Product(string name, ConsumptionCategory category, decimal unitPrice)
    {
        if (string.IsNullOrWhiteSpace(name))
        {
            throw new ArgumentException("The product name is required.", nameof(name));
        }

        if (unitPrice < 0)
        {
            throw new ArgumentOutOfRangeException(nameof(unitPrice), "The unit price cannot be negative.");
        }

        Name = name.Trim();
        Category = category;
        UnitPrice = unitPrice;
    }

    public void UpdatePrice(decimal unitPrice)
    {
        if (unitPrice < 0)
        {
            throw new ArgumentOutOfRangeException(nameof(unitPrice), "The unit price cannot be negative.");
        }

        UnitPrice = unitPrice;
    }
}
