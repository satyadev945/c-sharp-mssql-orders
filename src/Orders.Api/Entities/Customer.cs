namespace Orders.Api.Entities;

public sealed class Customer
{
    public int CustomerId { get; set; }
    public string FullName { get; set; } = "";
    public string? Email { get; set; }
    public bool IsActive { get; set; }
    public DateTime CreatedAt { get; set; }
}
