using FactoryMethod.Domain;

namespace FactoryMethod.Application;

public interface IRoomRepository
{
    Task<Room?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task AddAsync(Room room, CancellationToken cancellationToken = default);
    Task UpdateAsync(Room room, CancellationToken cancellationToken = default);
}

public interface IStayRepository
{
    Task<Stay?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task<Stay?> GetActiveByRoomIdAsync(Guid roomId, CancellationToken cancellationToken = default);
    Task AddAsync(Stay stay, CancellationToken cancellationToken = default);
    Task UpdateAsync(Stay stay, CancellationToken cancellationToken = default);
}

public interface IProductRepository
{
    Task<Product?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task AddAsync(Product product, CancellationToken cancellationToken = default);
    Task UpdateAsync(Product product, CancellationToken cancellationToken = default);
}

public interface IChargeRepository
{
    Task AddAsync(ChargeLine charge, CancellationToken cancellationToken = default);
    Task<IReadOnlyCollection<ChargeLine>> GetByStayIdAsync(Guid stayId, CancellationToken cancellationToken = default);
}
