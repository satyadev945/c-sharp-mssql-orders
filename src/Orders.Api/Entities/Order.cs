namespace Orders.Api.Entities;

public sealed class Order
{
    public int OrderId { get; set; }
    public int CustomerId { get; set; }
    public string Status { get; set; } = "";
    public decimal TotalAmount { get; set; }
    public DateTime CreatedAt { get; set; }
}
