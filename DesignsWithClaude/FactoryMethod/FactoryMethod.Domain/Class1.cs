namespace FactoryMethod.Domain;

public sealed record ChargeCreationRequest
{
    public required Stay Stay { get; init; }
    public required Room Room { get; init; }
    public Guid? ProductId { get; init; }
    public string? ProductName { get; init; }
    public ConsumptionCategory? Category { get; init; }
    public decimal UnitPrice { get; init; }
    public int Quantity { get; init; }
    public DateOnly? CheckOutDate { get; init; }
    public DateTimeOffset OccurredAt { get; init; } = DateTimeOffset.UtcNow;
    public required string Responsible { get; init; }
}

public abstract class ChargeFactory
{
    public ChargeLine CreateCharge(ChargeCreationRequest request)
    {
        ArgumentNullException.ThrowIfNull(request);
        ValidateRequest(request);
        return CreateChargeCore(request);
    }

    protected abstract void ValidateRequest(ChargeCreationRequest request);
    protected abstract ChargeLine CreateChargeCore(ChargeCreationRequest request);
}

public sealed class RoomStayChargeFactory : ChargeFactory
{
    protected override void ValidateRequest(ChargeCreationRequest request)
    {
        if (request.UnitPrice < 0)
        {
            throw new ArgumentOutOfRangeException(nameof(request.UnitPrice), "The daily rate cannot be negative.");
        }

        if (request.CheckOutDate is null)
        {
            throw new InvalidOperationException("The check-out date is required to calculate room charges.");
        }

        if (request.CheckOutDate.Value <= request.Stay.CheckInDate)
        {
            throw new InvalidOperationException("The check-out date must be after the check-in date.");
        }

        if (request.Stay.RoomId != request.Room.Id)
        {
            throw new InvalidOperationException("The stay belongs to a different room.");
        }
    }

    protected override ChargeLine CreateChargeCore(ChargeCreationRequest request)
    {
        var nights = request.CheckOutDate!.Value.DayNumber - request.Stay.CheckInDate.DayNumber;

        return new ChargeLine(
            request.Stay.Id,
            ChargeType.RoomStay,
            $"Room {request.Room.Number}: {nights} nightly charge(s)",
            nights,
            request.UnitPrice,
            request.OccurredAt,
            request.Responsible);
    }
}

public sealed class ConsumptionChargeFactory : ChargeFactory
{
    protected override void ValidateRequest(ChargeCreationRequest request)
    {
        if (!request.Stay.IsActive)
        {
            throw new InvalidOperationException("Consumption cannot be charged to an ended stay.");
        }

        if (request.Stay.RoomId != request.Room.Id)
        {
            throw new InvalidOperationException("The stay is not active for the selected room.");
        }

        if (request.Room.ActiveStayId != request.Stay.Id)
        {
            throw new InvalidOperationException("The selected room does not reference this active stay.");
        }

        if (!request.ProductId.HasValue)
        {
            throw new InvalidOperationException("A product is required for consumption charges.");
        }

        if (string.IsNullOrWhiteSpace(request.ProductName))
        {
            throw new InvalidOperationException("The product name is required for consumption charges.");
        }

        if (request.Quantity <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(request.Quantity), "Quantity must be greater than zero.");
        }

        if (request.UnitPrice < 0)
        {
            throw new ArgumentOutOfRangeException(nameof(request.UnitPrice), "The unit price cannot be negative.");
        }
    }

    protected override ChargeLine CreateChargeCore(ChargeCreationRequest request)
    {
        return new ChargeLine(
            request.Stay.Id,
            ChargeType.Consumption,
            request.ProductName!.Trim(),
            request.Quantity,
            request.UnitPrice,
            request.OccurredAt,
            request.Responsible,
            request.ProductId);
    }
}
