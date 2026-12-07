using Microsoft.EntityFrameworkCore;
using Npgsql;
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
        return await _db.Orders
            .FromSqlInterpolated($"""
                SELECT order_id, customer_id, status, total_amount, created_at
                FROM orders
                WHERE COALESCE(status, 'NEW') = {status}
                  AND created_at >= CURRENT_TIMESTAMP - INTERVAL '30 days'
                  AND LENGTH(status) > 0
                ORDER BY order_id DESC
                LIMIT {limit}
                """)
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
        await using var connection = new NpgsqlConnection(_db.Database.GetConnectionString());
        await connection.OpenAsync();
        await using var command = new NpgsqlCommand("CALL usp_touch_order(@order_id)", connection);
        command.Parameters.Add(new NpgsqlParameter("order_id", NpgsqlTypes.NpgsqlDbType.Integer) { Value = orderId });
        await command.ExecuteNonQueryAsync();
    }

    public async Task<bool> CanConnectAsync()
    {
        var ok = await _db.Database
            .SqlQuery<int>($"SELECT 1 AS \"Value\"")
            .SingleAsync();
        return ok == 1;
    }
}
