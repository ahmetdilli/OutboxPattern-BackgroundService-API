using Microsoft.EntityFrameworkCore;
using OutboxPattern.BackgroundService.Domain.Entities;

namespace OutboxPattern.Infrastructure.Context
{
    public sealed class OutboxPatternDbContext : DbContext
    {
        public OutboxPatternDbContext(DbContextOptions options) : base(options)
        {

        }

        public DbSet<Order> Orders { get; set; }
        public DbSet<OutboxOrder> OutboxOrders { get; set; }

    }
}
