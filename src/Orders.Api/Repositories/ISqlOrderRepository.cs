using Orders.Api.Entities;

namespace Orders.Api.Repositories;

public interface ISqlOrderRepository
{
    Task<List<Order>> FindRecentAsync(string status, int limit);
    Task<int> InsertAsync(int customerId, string status, decimal totalAmount);
    Task TouchAsync(int orderId);
    Task<bool> CanConnectAsync();
}
