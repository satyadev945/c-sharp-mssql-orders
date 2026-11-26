using Microsoft.AspNetCore.Mvc;
using Orders.Api.Services;

namespace Orders.Api.Controllers;

[ApiController]
[Route("api/health")]
public sealed class HealthController : ControllerBase
{
    private readonly OrderService _orders;

    public HealthController(OrderService orders)
    {
        _orders = orders;
    }

    [HttpGet("db")]
    public async Task<IActionResult> Db()
    {
        var ok = await _orders.CanConnectAsync();
        return Ok(new { database = "mssql", ok });
    }
}
