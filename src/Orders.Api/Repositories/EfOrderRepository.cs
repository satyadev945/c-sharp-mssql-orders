using Microsoft.EntityFrameworkCore;
using Orders.Api.Data;
using Orders.Api.Entities;

namespace Orders.Api.Repositories;

public sealed class EfOrderRepository : IEfOrderRepository
{
    private readonly OrdersDbContext _db;

    public EfOrderRepository(OrdersDbContext db)
    {
        _db = db;
    }

    public Task<List<Order>> FindByStatusAsync(string status)
    {
        return _db.Orders
            .FromSqlRaw(
                "SELECT order_id, customer_id, status, total_amount, created_at FROM [dbo].[orders] WITH (NOLOCK) WHERE status = {0}",
                status)
            .ToListAsync();
    }
}
