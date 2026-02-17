using Orders.Domain;

namespace Orders.Application.Interfaces;

public interface IOrderRepository
{
    Task AddAsync(Order order);
    Task<List<Order>> GetAllAsync();
    Task<Order?> GetByIdAsync(Guid id);

    Task UpdateAsync(Order order);
    IQueryable<Order> GetQueryable();


}
