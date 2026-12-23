using FactoryMethod.Application;
using Microsoft.AspNetCore.Mvc;

namespace FactoryMethod.Api.Controllers;

[ApiController]
[Route("stays")]
[Produces("application/json")]
public sealed class StaysController : ControllerBase
{
    private readonly HotelBillingService service;

    public StaysController(HotelBillingService service)
    {
        this.service = service;
    }

    [HttpPost]
    [ProducesResponseType(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> Create([FromBody] CreateStayRequest request, CancellationToken cancellationToken)
    {
        try
        {
            var stay = await service.CreateStayAsync(request.RoomId, request.GuestName, request.CheckInDate, cancellationToken);
            return Created($"/stays/{stay.Id}", stay);
        }
        catch (Exception exception) when (exception is ArgumentException or InvalidOperationException)
        {
            return BadRequest(new { error = exception.Message });
        }
    }

    [HttpPost("{stayId:guid}/check-out")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> CheckOut(Guid stayId, [FromBody] CheckOutRequest request, CancellationToken cancellationToken)
    {
        try
        {
            await service.CheckOutAsync(stayId, request.CheckOutDate, cancellationToken);
            return NoContent();
        }
        catch (Exception exception) when (exception is ArgumentException or InvalidOperationException)
        {
            return BadRequest(new { error = exception.Message });
        }
    }

    [HttpPost("{stayId:guid}/room-charges")]
    [ProducesResponseType(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> CreateRoomCharge(Guid stayId, [FromBody] CreateRoomChargeRequest request, CancellationToken cancellationToken)
    {
        try
        {
            var charge = await service.AddRoomChargeAsync(stayId, request.DailyRate, request.CheckOutDate, request.Responsible, cancellationToken);
            return Created($"/stays/{stayId}/charges/{charge.Id}", charge);
        }
        catch (Exception exception) when (exception is ArgumentException or InvalidOperationException)
        {
            return BadRequest(new { error = exception.Message });
        }
    }

    [HttpGet("{stayId:guid}/charges")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<IActionResult> GetCharges(Guid stayId, CancellationToken cancellationToken)
    {
        var charges = await service.GetStayChargesAsync(stayId, cancellationToken);
        return Ok(charges);
    }

    [HttpGet("{stayId:guid}/billing")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<IActionResult> GetBilling(Guid stayId, CancellationToken cancellationToken)
    {
        var charges = await service.GetStayChargesAsync(stayId, cancellationToken);
        var total = charges.Sum(charge => charge.Total);
        return Ok(new { stayId, charges, total });
    }
}
