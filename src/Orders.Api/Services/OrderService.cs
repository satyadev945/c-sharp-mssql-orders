using Orders.Api.Entities;
using Orders.Api.Models;
using Orders.Api.Repositories;

namespace Orders.Api.Services;

public sealed class OrderService
{
    private readonly ISqlOrderRepository _sql;
    private readonly IEfOrderRepository _ef;

    public OrderService(ISqlOrderRepository sql, IEfOrderRepository ef)
    {
        _sql = sql;
        _ef = ef;
    }

    public async Task<IReadOnlyList<OrderResponse>> FindRecentAsync(string status, int limit)
    {
        var rows = await _sql.FindRecentAsync(status, limit);
        return rows.Select(Map).ToList();
    }

    public async Task<IReadOnlyList<OrderResponse>> FindByStatusAsync(string status)
    {
        var rows = await _ef.FindByStatusAsync(status);
        return rows.Select(Map).ToList();
    }

    public async Task<CreateOrderResponse> CreateAsync(CreateOrderRequest request)
    {
        var id = await _sql.InsertAsync(request.CustomerId, request.Status, request.TotalAmount);
        return new CreateOrderResponse(id);
    }

    public Task TouchAsync(int orderId)
    {
        return _sql.TouchAsync(orderId);
    }

    public Task<bool> CanConnectAsync()
    {
        return _sql.CanConnectAsync();
    }

    private static OrderResponse Map(Order order)
    {
        return new OrderResponse(order.OrderId, order.CustomerId, order.Status, order.TotalAmount, order.CreatedAt);
    }
}
