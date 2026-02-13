namespace Orders.Domain;

public class Order
{
    public Guid Id { get; private set; }

    public string ProductName { get; private set; }

    public decimal Price { get; private set; }

    public DateTime CreatedAt { get; private set; }

    public string CreatedBy { get; private set; }

    private Order() { } // Required by EF Core

    public Order(string productName, decimal price, string createdBy)
    {
        Id = Guid.NewGuid();
        ProductName = productName;
        Price = price;
        CreatedAt = DateTime.UtcNow;
        CreatedBy = createdBy;
    }
}
