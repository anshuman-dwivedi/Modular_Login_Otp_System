using Orders.Application.Interfaces;
using Orders.Domain;
using OrderFlow.SharedKernel.Interfaces;
namespace Orders.Application.Services;

public class OrderService
{
    private readonly IOrderRepository _orderRepository;
    private readonly ICurrentUserService _currentUserService;

    public OrderService(
        IOrderRepository orderRepository,
        ICurrentUserService currentUserService)
    {
        _orderRepository = orderRepository;
        _currentUserService = currentUserService;
    }

    public async Task CreateOrderAsync(string productName, decimal price)
    {
        var createdBy = _currentUserService.PhoneNumber
                        ?? throw new Exception("User not authenticated");

        var order = new Order(productName, price, createdBy);

        await _orderRepository.AddAsync(order);
    }

    public async Task<List<Order>> GetOrdersAsync()
    {
        return await _orderRepository.GetAllAsync();
    }
}
