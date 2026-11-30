using Microsoft.EntityFrameworkCore;
using OutboxPattern.Application.Interfaces;
using OutboxPattern.BackgroundService.Domain.Entities;
using OutboxPattern.Infrastructure.Context;

namespace OutboxPattern.Infrastructure.Repository
{
    public class OrderRepository : IOrderRepository
    {
        private readonly OutboxPatternDbContext _context;

        public OrderRepository(OutboxPatternDbContext context)
        {
            _context = context;
        }
        public async Task AddOrder(Order order)
        {
            await _context.Orders.AddAsync(order);

            var outboxOrder = new OutboxOrder
            {
                CreateAt = DateTimeOffset.UtcNow,
                OrderId = order.Id                
            };

            await _context.AddAsync(outboxOrder);

            await _context.SaveChangesAsync();
        }

        public async Task<IList<Order>> GetAllOrders()
        {
            return await _context.Orders.ToListAsync();
        }

    }
}
