using Microsoft.EntityFrameworkCore;
using Orders.Api.Data;
using Orders.Api.Entities;

namespace Orders.Api.Repositories;

public sealed class SqlOrderRepository : ISqlOrderRepository
{
    private readonly OrdersDbContext _context;

    public SqlOrderRepository(OrdersDbContext context)
    {
        _context = context;
    }

    public async Task<List<Order>> FindRecentAsync(string status, int limit)
    {
        var thirtyDaysAgo = DateTime.Now.AddDays(-30);

        return await _context.Orders
            .Where(o => o.Status != null && o.Status.Length > 0 && o.Status == status && o.CreatedAt >= thirtyDaysAgo)
            .OrderByDescending(o => o.OrderId)
            .Take(limit)
            .ToListAsync();
    }

    public async Task<int> InsertAsync(int customerId, string status, decimal totalAmount)
    {
        var order = new Order
        {
            CustomerId = customerId,
            Status = status,
            TotalAmount = totalAmount
        };

        _context.Orders.Add(order);
        await _context.SaveChangesAsync();
        return order.OrderId;
    }

    public async Task TouchAsync(int orderId)
    {
        await _context.Database.ExecuteSqlRawAsync(
            "EXEC dbo.usp_touch_order @order_id = {0}", orderId);
    }

    public async Task<bool> CanConnectAsync()
    {
        return await _context.Database.CanConnectAsync();
    }
}
