using FactoryMethod.Application;
using FactoryMethod.Domain;
using MongoDB.Bson;
using MongoDB.Bson.Serialization;
using MongoDB.Bson.Serialization.Serializers;
using MongoDB.Driver;

namespace FactoryMethod.Infrastructure;

public sealed class MongoDbOptions
{
    public string ConnectionString { get; init; } = "mongodb://localhost:27017";
    public string DatabaseName { get; init; } = "hotel_factory_method";
}

public sealed class MongoDbContext
{
    public MongoDbContext(MongoDbOptions options)
    {
        BsonSerializer.RegisterSerializer(new GuidSerializer(GuidRepresentation.Standard));

        ArgumentException.ThrowIfNullOrWhiteSpace(options.ConnectionString);
        ArgumentException.ThrowIfNullOrWhiteSpace(options.DatabaseName);

        var client = new MongoClient(options.ConnectionString);
        Database = client.GetDatabase(options.DatabaseName);
    }

    public IMongoDatabase Database { get; }

    public IMongoCollection<Room> Rooms => Database.GetCollection<Room>("rooms");
    public IMongoCollection<Stay> Stays => Database.GetCollection<Stay>("stays");
    public IMongoCollection<Product> Products => Database.GetCollection<Product>("products");
    public IMongoCollection<ChargeLine> ChargeLines => Database.GetCollection<ChargeLine>("charge_lines");
}

public sealed class MongoRoomRepository : IRoomRepository
{
    private readonly IMongoCollection<Room> rooms;

    public MongoRoomRepository(MongoDbContext context)
    {
        rooms = context.Rooms;
    }

    public async Task<Room?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        return await rooms.Find(room => room.Id == id).FirstOrDefaultAsync(cancellationToken);
    }

    public async Task AddAsync(Room room, CancellationToken cancellationToken = default)
    {
        await rooms.InsertOneAsync(room, cancellationToken: cancellationToken);
    }

    public async Task UpdateAsync(Room room, CancellationToken cancellationToken = default)
    {
        await rooms.ReplaceOneAsync(item => item.Id == room.Id, room, new ReplaceOptions { IsUpsert = true }, cancellationToken);
    }
}

public sealed class MongoStayRepository : IStayRepository
{
    private readonly IMongoCollection<Stay> stays;

    public MongoStayRepository(MongoDbContext context)
    {
        stays = context.Stays;
    }

    public async Task<Stay?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        return await stays.Find(stay => stay.Id == id).FirstOrDefaultAsync(cancellationToken);
    }

    public async Task<Stay?> GetActiveByRoomIdAsync(Guid roomId, CancellationToken cancellationToken = default)
    {
        return await stays.Find(stay => stay.RoomId == roomId && stay.IsActive).FirstOrDefaultAsync(cancellationToken);
    }

    public async Task AddAsync(Stay stay, CancellationToken cancellationToken = default)
    {
        await stays.InsertOneAsync(stay, cancellationToken: cancellationToken);
    }

    public async Task UpdateAsync(Stay stay, CancellationToken cancellationToken = default)
    {
        await stays.ReplaceOneAsync(item => item.Id == stay.Id, stay, new ReplaceOptions { IsUpsert = true }, cancellationToken);
    }
}

public sealed class MongoProductRepository : IProductRepository
{
    private readonly IMongoCollection<Product> products;

    public MongoProductRepository(MongoDbContext context)
    {
        products = context.Products;
    }

    public async Task<Product?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        return await products.Find(product => product.Id == id).FirstOrDefaultAsync(cancellationToken);
    }

    public async Task AddAsync(Product product, CancellationToken cancellationToken = default)
    {
        await products.InsertOneAsync(product, cancellationToken: cancellationToken);
    }

    public async Task UpdateAsync(Product product, CancellationToken cancellationToken = default)
    {
        await products.ReplaceOneAsync(item => item.Id == product.Id, product, new ReplaceOptions { IsUpsert = true }, cancellationToken);
    }
}

public sealed class MongoChargeRepository : IChargeRepository
{
    private readonly IMongoCollection<ChargeLine> charges;

    public MongoChargeRepository(MongoDbContext context)
    {
        charges = context.ChargeLines;
    }

    public async Task AddAsync(ChargeLine charge, CancellationToken cancellationToken = default)
    {
        await charges.InsertOneAsync(charge, cancellationToken: cancellationToken);
    }

    public async Task<IReadOnlyCollection<ChargeLine>> GetByStayIdAsync(Guid stayId, CancellationToken cancellationToken = default)
    {
        var result = await charges.Find(charge => charge.StayId == stayId)
            .SortBy(charge => charge.OccurredAt)
            .ToListAsync(cancellationToken);

        return result;
    }
}
