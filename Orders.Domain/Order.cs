namespace Orders.Domain;

public class Order
{
    public Guid Id { get; private set; }

    public string ProductName { get; private set; }

    public decimal Price { get; private set; }

    public DateTime CreatedAt { get; private set; }

    public string CreatedBy { get; private set; }
    public OrderStatus Status { get; private set; }

    public byte[] RowVersion { get; private set; }


    private Order() { } // Required by EF Core

    public Order(string productName, decimal price, string createdBy)
    {
        if (string.IsNullOrWhiteSpace(productName))
            throw new ArgumentException("Product name is required");

        if (price <= 0)
            throw new ArgumentException("Price must be greater than zero");

        if (string.IsNullOrWhiteSpace(createdBy))
            throw new ArgumentException("CreatedBy is required");

        Id = Guid.NewGuid();
        ProductName = productName;
        Price = price;
        CreatedAt = DateTime.UtcNow;
        CreatedBy = createdBy;
        Status = OrderStatus.Pending;
    }
    public void Pay(string paidBy)
    {
        if (Status != OrderStatus.Pending)
            throw new InvalidOperationException("Only pending orders can be paid");

        if (CreatedBy != paidBy)
            throw new InvalidOperationException("You can only pay your own order");

        Status = OrderStatus.Paid;
    }

    public void Cancel(string requestedBy)
    {
        if (CreatedBy != requestedBy)
            throw new InvalidOperationException("Only creator can cancel order");

        if (Status == OrderStatus.Paid)
            throw new InvalidOperationException("Paid order cannot be cancelled");

        Status = OrderStatus.Cancelled;
    }


}
