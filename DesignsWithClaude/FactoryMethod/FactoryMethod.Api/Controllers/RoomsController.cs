using FactoryMethod.Application;
using Microsoft.AspNetCore.Mvc;

namespace FactoryMethod.Api.Controllers;

[ApiController]
[Route("rooms")]
[Produces("application/json")]
public sealed class RoomsController : ControllerBase
{
    private readonly HotelBillingService service;

    public RoomsController(HotelBillingService service)
    {
        this.service = service;
    }

    [HttpPost]
    [ProducesResponseType(typeof(RoomResponse), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> Create([FromBody] CreateRoomRequest request, CancellationToken cancellationToken)
    {
        try
        {
            var room = await service.CreateRoomAsync(request.Number, cancellationToken);
            return Created($"/rooms/{room.Id}", room);
        }
        catch (ArgumentException exception)
        {
            return BadRequest(new { error = exception.Message });
        }
    }

    [HttpPost("{roomId:guid}/consumptions")]
    [ProducesResponseType(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> AddConsumption(Guid roomId, [FromBody] CreateConsumptionRequest request, CancellationToken cancellationToken)
    {
        try
        {
            var charge = await service.AddConsumptionAsync(roomId, request.ProductId, request.Quantity, request.Responsible, cancellationToken);
            return Created($"/stays/{charge.StayId}/charges/{charge.Id}", charge);
        }
        catch (Exception exception) when (exception is ArgumentException or InvalidOperationException)
        {
            return BadRequest(new { error = exception.Message });
        }
    }
}

public sealed record RoomResponse(Guid Id, string Number, Guid? ActiveStayId);
