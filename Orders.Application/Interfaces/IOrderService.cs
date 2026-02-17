using Orders.Domain;

public interface IOrderService
{
    Task CreateOrderAsync(string productName, decimal price);
    Task<List<Order>> GetOrdersAsync();
    Task PayOrderAsync(Guid orderId);
    Task CancelOrderAsync(Guid orderId);

    Task<PagedResult<Order>> GetPagedAsync(int page, int pageSize);


}

