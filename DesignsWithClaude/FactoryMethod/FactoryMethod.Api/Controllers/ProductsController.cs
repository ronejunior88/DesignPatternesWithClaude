using FactoryMethod.Application;
using FactoryMethod.Domain;
using Microsoft.AspNetCore.Mvc;

namespace FactoryMethod.Api.Controllers;

[ApiController]
[Route("products")]
[Produces("application/json")]
public sealed class ProductsController : ControllerBase
{
    private readonly HotelBillingService service;

    public ProductsController(HotelBillingService service)
    {
        this.service = service;
    }

    [HttpPost]
    [ProducesResponseType(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> Create([FromBody] CreateProductRequest request, CancellationToken cancellationToken)
    {
        if (!TryParseCategory(request.Category, out var category))
        {
            return BadRequest(new { error = "Category must be Frigobar, Armários or Cozinha." });
        }

        try
        {
            var product = await service.CreateProductAsync(request.Name, category, request.UnitPrice, cancellationToken);
            return Created($"/products/{product.Id}", product);
        }
        catch (ArgumentException exception)
        {
            return BadRequest(new { error = exception.Message });
        }
    }

    [HttpPatch("{productId:guid}/price")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> UpdatePrice(Guid productId, [FromBody] UpdateProductPriceRequest request, CancellationToken cancellationToken)
    {
        try
        {
            await service.UpdateProductPriceAsync(productId, request.UnitPrice, cancellationToken);
            return NoContent();
        }
        catch (Exception exception) when (exception is ArgumentException or InvalidOperationException)
        {
            return BadRequest(new { error = exception.Message });
        }
    }

    private static bool TryParseCategory(string category, out ConsumptionCategory parsedCategory)
    {
        parsedCategory = category.Trim().ToLowerInvariant() switch
        {
            "frigobar" or "minibar" => ConsumptionCategory.Minibar,
            "armários" or "armarios" or "cabinets" => ConsumptionCategory.Cabinets,
            "cozinha" or "kitchen" => ConsumptionCategory.Kitchen,
            _ => (ConsumptionCategory)(-1)
        };

        return parsedCategory != (ConsumptionCategory)(-1);
    }
}
