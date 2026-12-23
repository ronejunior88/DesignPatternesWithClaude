using FactoryMethod.Domain;

namespace FactoryMethod.Tests;

public class ChargeFactoryTests
{
    [Fact]
    public void RoomStayThreeNightsAt180Produces540()
    {
        var room = new Room("101");
        var stay = new Stay(room.Id, "Guest", new DateOnly(2026, 1, 10));
        room.AssignActiveStay(stay.Id);

        var charge = new RoomStayChargeFactory().CreateCharge(new ChargeCreationRequest
        {
            Stay = stay,
            Room = room,
            UnitPrice = 180m,
            Quantity = 1,
            CheckOutDate = new DateOnly(2026, 1, 13),
            Responsible = "Front Desk"
        });

        Assert.Equal(3, charge.Quantity);
        Assert.Equal(540m, charge.Total);
        Assert.Equal(180m, charge.UnitPrice);
        Assert.Equal(ChargeType.RoomStay, charge.Type);
    }

    [Fact]
    public void ConsumptionUsesActiveStayAndCurrentProductPrice()
    {
        var room = new Room("202");
        var stay = new Stay(room.Id, "Guest", new DateOnly(2026, 1, 10));
        room.AssignActiveStay(stay.Id);
        var product = new Product("Water", ConsumptionCategory.Minibar, 8m);

        var charge = new ConsumptionChargeFactory().CreateCharge(new ChargeCreationRequest
        {
            Stay = stay,
            Room = room,
            ProductId = product.Id,
            ProductName = product.Name,
            Category = product.Category,
            UnitPrice = product.UnitPrice,
            Quantity = 2,
            Responsible = "Housekeeping"
        });

        Assert.Equal(stay.Id, charge.StayId);
        Assert.Equal(product.Id, charge.ProductId);
        Assert.Equal(16m, charge.Total);
        Assert.Equal(ChargeType.Consumption, charge.Type);
    }

    [Fact]
    public void ConsumptionCannotUseEndedStay()
    {
        var room = new Room("303");
        var stay = new Stay(room.Id, "Guest", new DateOnly(2026, 1, 10));
        stay.CheckOut(new DateOnly(2026, 1, 12));
        room.AssignActiveStay(stay.Id);
        var product = new Product("Snack", ConsumptionCategory.Minibar, 12m);

        Assert.Throws<InvalidOperationException>(() => new ConsumptionChargeFactory().CreateCharge(new ChargeCreationRequest
        {
            Stay = stay,
            Room = room,
            ProductId = product.Id,
            ProductName = product.Name,
            Category = product.Category,
            UnitPrice = product.UnitPrice,
            Quantity = 1,
            Responsible = "Housekeeping"
        }));
    }

    [Fact]
    public void PriceChangeDoesNotAlterExistingCharge()
    {
        var room = new Room("404");
        var stay = new Stay(room.Id, "Guest", new DateOnly(2026, 1, 10));
        room.AssignActiveStay(stay.Id);
        var product = new Product("Juice", ConsumptionCategory.Kitchen, 10m);

        var charge = new ConsumptionChargeFactory().CreateCharge(new ChargeCreationRequest
        {
            Stay = stay,
            Room = room,
            ProductId = product.Id,
            ProductName = product.Name,
            Category = product.Category,
            UnitPrice = product.UnitPrice,
            Quantity = 1,
            Responsible = "Kitchen"
        });

        product.UpdatePrice(15m);

        Assert.Equal(10m, charge.UnitPrice);
        Assert.Equal(15m, product.UnitPrice);
        Assert.Equal(10m, charge.Total);
    }
}
