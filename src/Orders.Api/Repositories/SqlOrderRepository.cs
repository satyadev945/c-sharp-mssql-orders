using Npgsql;
using Microsoft.EntityFrameworkCore;
using Orders.Api.Data;
using Orders.Api.Entities;

namespace Orders.Api.Repositories;

public sealed class SqlOrderRepository : ISqlOrderRepository
{
    private readonly OrdersDbContext _db;

    public SqlOrderRepository(OrdersDbContext db)
    {
        _db = db;
    }

    public async Task<List<Order>> FindRecentAsync(string status, int limit)
    {
        const string sql = """
            SELECT order_id, customer_id, status, total_amount, created_at
            FROM orders
            WHERE COALESCE(status, 'NEW') = @status
              AND created_at >= CURRENT_TIMESTAMP - INTERVAL '30 days'
              AND LENGTH(status) > 0
            ORDER BY order_id DESC
            LIMIT @limit
            """;

        return await _db.Orders
            .FromSqlRaw(sql, new NpgsqlParameter("limit", limit), new NpgsqlParameter("status", status))
            .AsNoTracking()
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
        _db.Orders.Add(order);
        await _db.SaveChangesAsync();
        return order.OrderId;
    }

    public async Task TouchAsync(int orderId)
    {
        await _db.Database.ExecuteSqlRawAsync(
            "CALL usp_touch_order(@orderId)",
            new NpgsqlParameter("orderId", orderId));
    }

    public async Task<bool> CanConnectAsync()
    {
        var result = await _db.Database
            .SqlQueryRaw<int>("SELECT 1 AS \"Value\"")
            .ToListAsync();
        return result.Single() == 1;
    }
}
