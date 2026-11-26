using Orders.Api.Entities;

namespace Orders.Api.Repositories;

public interface IEfOrderRepository
{
    Task<List<Order>> FindByStatusAsync(string status);
}
