using FactoryMethod.Domain;

namespace FactoryMethod.Application;

public sealed class HotelBillingService
{
    private readonly IRoomRepository rooms;
    private readonly IStayRepository stays;
    private readonly IProductRepository products;
    private readonly IChargeRepository charges;

    public HotelBillingService(
        IRoomRepository rooms,
        IStayRepository stays,
        IProductRepository products,
        IChargeRepository charges)
    {
        this.rooms = rooms;
        this.stays = stays;
        this.products = products;
        this.charges = charges;
    }

    public async Task<Room> CreateRoomAsync(string number, CancellationToken cancellationToken = default)
    {
        var room = new Room(number);
        await rooms.AddAsync(room, cancellationToken);
        return room;
    }

    public async Task<Stay> CreateStayAsync(Guid roomId, string guestName, DateOnly checkInDate, CancellationToken cancellationToken = default)
    {
        var room = await rooms.GetByIdAsync(roomId, cancellationToken)
            ?? throw new InvalidOperationException("Room not found.");

        var activeStay = await stays.GetActiveByRoomIdAsync(roomId, cancellationToken);
        if (activeStay is not null)
        {
            throw new InvalidOperationException("The room already has an active stay.");
        }

        var stay = new Stay(roomId, guestName, checkInDate);
        room.AssignActiveStay(stay.Id);
        await stays.AddAsync(stay, cancellationToken);
        await rooms.UpdateAsync(room, cancellationToken);
        return stay;
    }

    public async Task CheckOutAsync(Guid stayId, DateOnly checkOutDate, CancellationToken cancellationToken = default)
    {
        var stay = await stays.GetByIdAsync(stayId, cancellationToken)
            ?? throw new InvalidOperationException("Stay not found.");

        stay.CheckOut(checkOutDate);

        var room = await rooms.GetByIdAsync(stay.RoomId, cancellationToken)
            ?? throw new InvalidOperationException("Room not found.");

        room.ReleaseActiveStay();
        await stays.UpdateAsync(stay, cancellationToken);
        await rooms.UpdateAsync(room, cancellationToken);
    }

    public async Task<Product> CreateProductAsync(string name, ConsumptionCategory category, decimal unitPrice, CancellationToken cancellationToken = default)
    {
        var product = new Product(name, category, unitPrice);
        await products.AddAsync(product, cancellationToken);
        return product;
    }

    public async Task UpdateProductPriceAsync(Guid productId, decimal unitPrice, CancellationToken cancellationToken = default)
    {
        var product = await products.GetByIdAsync(productId, cancellationToken)
            ?? throw new InvalidOperationException("Product not found.");

        product.UpdatePrice(unitPrice);
        await products.UpdateAsync(product, cancellationToken);
    }

    public async Task<ChargeLine> AddRoomChargeAsync(
        Guid stayId,
        decimal dailyRate,
        DateOnly checkOutDate,
        string responsible,
        CancellationToken cancellationToken = default)
    {
        var stay = await stays.GetByIdAsync(stayId, cancellationToken)
            ?? throw new InvalidOperationException("Stay not found.");

        var room = await rooms.GetByIdAsync(stay.RoomId, cancellationToken)
            ?? throw new InvalidOperationException("Room not found.");

        var charge = new RoomStayChargeFactory().CreateCharge(new ChargeCreationRequest
        {
            Stay = stay,
            Room = room,
            UnitPrice = dailyRate,
            Quantity = 1,
            CheckOutDate = checkOutDate,
            Responsible = responsible
        });

        await charges.AddAsync(charge, cancellationToken);
        return charge;
    }

    public async Task<ChargeLine> AddConsumptionAsync(
        Guid roomId,
        Guid productId,
        int quantity,
        string responsible,
        CancellationToken cancellationToken = default)
    {
        var room = await rooms.GetByIdAsync(roomId, cancellationToken)
            ?? throw new InvalidOperationException("Room not found.");

        if (!room.ActiveStayId.HasValue)
        {
            throw new InvalidOperationException("The room has no active stay.");
        }

        var stay = await stays.GetByIdAsync(room.ActiveStayId.Value, cancellationToken)
            ?? throw new InvalidOperationException("Active stay not found.");

        if (!stay.IsActive)
        {
            throw new InvalidOperationException("Consumption cannot be charged to an ended stay.");
        }

        var product = await products.GetByIdAsync(productId, cancellationToken)
            ?? throw new InvalidOperationException("Product not found.");

        var charge = new ConsumptionChargeFactory().CreateCharge(new ChargeCreationRequest
        {
            Stay = stay,
            Room = room,
            ProductId = product.Id,
            ProductName = product.Name,
            Category = product.Category,
            UnitPrice = product.UnitPrice,
            Quantity = quantity,
            Responsible = responsible
        });

        await charges.AddAsync(charge, cancellationToken);
        return charge;
    }

    public async Task<IReadOnlyCollection<ChargeLine>> GetStayChargesAsync(Guid stayId, CancellationToken cancellationToken = default)
    {
        return await charges.GetByStayIdAsync(stayId, cancellationToken);
    }

    public async Task<decimal> GetStayTotalAsync(Guid stayId, CancellationToken cancellationToken = default)
    {
        var stayCharges = await charges.GetByStayIdAsync(stayId, cancellationToken);
        return stayCharges.Sum(charge => charge.Total);
    }
}
