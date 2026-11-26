namespace Orders.Api.Models;

public sealed record CreateOrderResponse(int OrderId);

public sealed record OrderResponse(
    int OrderId,
    int CustomerId,
    string Status,
    decimal TotalAmount,
    DateTime CreatedAt);
