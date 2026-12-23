namespace FactoryMethod.Api;

public sealed record CreateRoomRequest(string Number);
public sealed record CreateStayRequest(Guid RoomId, string GuestName, DateOnly CheckInDate);
public sealed record CheckOutRequest(DateOnly CheckOutDate);
public sealed record CreateProductRequest(string Name, string Category, decimal UnitPrice);
public sealed record UpdateProductPriceRequest(decimal UnitPrice);
public sealed record CreateConsumptionRequest(Guid ProductId, int Quantity, string Responsible);
public sealed record CreateRoomChargeRequest(decimal DailyRate, DateOnly CheckOutDate, string Responsible);
