using Orders.Application.Interfaces;
using Orders.Domain;
using OrderFlow.SharedKernel.Interfaces;
namespace Orders.Application.Services;
using Microsoft.EntityFrameworkCore;

public class OrderService : IOrderService
{
    private readonly IOrderRepository _orderRepository;
    private readonly ICurrentUserService _currentUserService;

    public OrderService(IOrderRepository orderRepository, ICurrentUserService currentUserService)
    {
        _orderRepository = orderRepository;
        _currentUserService = currentUserService;
    }

    public async Task CreateOrderAsync(string productName, decimal price)
    {
        var createdBy = _currentUserService.PhoneNumber ?? throw new Exception("User not authenticated");

        var order = new Order(productName, price, createdBy);

        await _orderRepository.AddAsync(order);
    }

    public async Task<List<Order>> GetOrdersAsync()
    {
        return await _orderRepository.GetAllAsync();
    }
    public async Task PayOrderAsync(Guid orderId)
    {
        var order = await _orderRepository.GetByIdAsync(orderId) ?? throw new Exception("Order not found");
        order.Pay();
        await _orderRepository.UpdateAsync(order);
    }
    public async Task CancelOrderAsync(Guid orderId)
    {
        var order = await _orderRepository.GetByIdAsync(orderId)
                    ?? throw new Exception("Order not found");

        var currentUser = _currentUserService.PhoneNumber
                          ?? throw new Exception("User not authenticated");

        order.Cancel(currentUser);

        await _orderRepository.UpdateAsync(order);
    }
    public async Task<PagedResult<Order>> GetPagedAsync(int page, int pageSize)
    {
        var query = _orderRepository.GetQueryable();
        var totalCount = await query.CountAsync();
        var items = await query.OrderByDescending(o => o.CreatedAt)
                               .Skip((page - 1) * pageSize)
                               .Take(pageSize)
                               .ToListAsync();
        return new PagedResult<Order>
        {
            Items = items,
            TotalCount = totalCount,
            Page = page,
            PageSize = pageSize
        };

    }
}
