using Microsoft.Data.SqlClient;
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
            SELECT TOP (@limit) order_id, customer_id, status, total_amount, created_at
            FROM [dbo].[orders] WITH (NOLOCK)
            WHERE ISNULL(status, 'NEW') = @status
              AND created_at >= DATEADD(day, -30, GETDATE())
              AND LEN(status) > 0
            ORDER BY order_id DESC
            """;

        return await _db.Orders
            .FromSqlRaw(sql, new SqlParameter("@limit", limit), new SqlParameter("@status", status))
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
            "EXEC dbo.usp_touch_order @order_id = @orderId",
            new SqlParameter("@orderId", orderId));
    }

    public async Task<bool> CanConnectAsync()
    {
        var result = await _db.Database
            .SqlQueryRaw<int>("SELECT CASE WHEN @@VERSION LIKE '%Microsoft%' THEN 1 ELSE 0 END AS [Value]")
            .ToListAsync();
        return result.Single() == 1;
    }
}
