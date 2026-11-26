using Microsoft.AspNetCore.Mvc;
using Orders.Api.Models;
using Orders.Api.Services;

namespace Orders.Api.Controllers;

[ApiController]
[Route("api/orders")]
public sealed class OrdersController : ControllerBase
{
    private readonly OrderService _orders;

    public OrdersController(OrderService orders)
    {
        _orders = orders;
    }

    [HttpGet]
    public async Task<IReadOnlyList<OrderResponse>> Recent([FromQuery] string status = "NEW", [FromQuery] int limit = 20)
    {
        return await _orders.FindRecentAsync(status, limit);
    }

    [HttpGet("ef")]
    public async Task<IReadOnlyList<OrderResponse>> ByStatus([FromQuery] string status)
    {
        return await _orders.FindByStatusAsync(status);
    }

    [HttpPost]
    public async Task<CreateOrderResponse> Create([FromBody] CreateOrderRequest request)
    {
        return await _orders.CreateAsync(request);
    }

    [HttpPost("{id:int}/touch")]
    public async Task<IActionResult> Touch(int id)
    {
        await _orders.TouchAsync(id);
        return Ok(new { status = "touched" });
    }
}
