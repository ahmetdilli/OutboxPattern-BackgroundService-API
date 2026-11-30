using OutboxPattern.BackgroundService.Domain.Entities;

namespace OutboxPattern.Application.Interfaces
{
    public interface IOrderRepository
    {
        Task<IList<Order>> GetAllOrders();
        Task AddOrder(Order order);
    }
}
