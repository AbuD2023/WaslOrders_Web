using Microsoft.AspNetCore.Mvc;
using WaslOrders.Application.UseCases;
using WaslOrders.Domain.Exceptions;

namespace WaslOrders.Web.Controllers.Api;

/// <summary>
/// Presentation API controller delegating order queries strictly to the Application layer.
/// </summary>
[ApiController]
[Route("api/orders")]
public sealed class OrdersApiController(GetOrdersUseCase getOrdersUseCase) : ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> GetOrders(
        [FromQuery] string? search,
        [FromQuery] string sortBy = "date",
        [FromQuery] string sortDir = "desc",
        CancellationToken cancellationToken = default)
    {
        try
        {
            var orders = await getOrdersUseCase.ExecuteAsync(
                new GetOrdersQuery(search, sortBy, sortDir),
                cancellationToken);

            return Ok(new
            {
                count = orders.Count,
                orders
            });
        }
        catch (OrdersFetchException ex)
        {
            return StatusCode(
                StatusCodes.Status503ServiceUnavailable,
                new { error = ex.Message });
        }
    }
}
