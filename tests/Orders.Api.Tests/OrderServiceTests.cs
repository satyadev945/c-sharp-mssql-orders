using Orders.Api.Entities;
using Xunit;
using Orders.Api.Models;
using Orders.Api.Repositories;
using Orders.Api.Services;

namespace Orders.Api.Tests;

public sealed class OrderServiceTests
{
    [Fact]
    public async Task CreateAsync_ReturnsTheNewOrderId()
    {
        var sql = new FakeSqlRepository();
        var service = new OrderService(sql, new FakeEfRepository());

        var response = await service.CreateAsync(new CreateOrderRequest(1, "NEW", 10.00m));

        Assert.Equal(7, response.OrderId);
        Assert.Equal((1, "NEW", 10.00m), sql.LastInsert);
    }

    private sealed class FakeSqlRepository : ISqlOrderRepository
    {
        public (int CustomerId, string Status, decimal TotalAmount)? LastInsert { get; private set; }

        public Task<List<Order>> FindRecentAsync(string status, int limit)
        {
            return Task.FromResult(new List<Order>());
        }

        public Task<int> InsertAsync(int customerId, string status, decimal totalAmount)
        {
            LastInsert = (customerId, status, totalAmount);
            return Task.FromResult(7);
        }

        public Task TouchAsync(int orderId)
        {
            return Task.CompletedTask;
        }

        public Task<bool> CanConnectAsync()
        {
            return Task.FromResult(true);
        }
    }

    private sealed class FakeEfRepository : IEfOrderRepository
    {
        public Task<List<Order>> FindByStatusAsync(string status)
        {
            return Task.FromResult(new List<Order>());
        }
    }
}
