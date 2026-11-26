namespace Orders.Api.Models;

public sealed record CreateOrderRequest(int CustomerId, string Status, decimal TotalAmount);
