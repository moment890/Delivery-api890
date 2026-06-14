using Microsoft.EntityFrameworkCore;
using Delivery_api890.Models;

namespace Delivery_api890.Data
{
    public class DeliveryDbContext : DbContext
    {
        public DeliveryDbContext(DbContextOptions<DeliveryDbContext> options)
             : base(options) { }

        public DbSet<Customer> Customers => Set<Customer>();
        public DbSet<Order> Orders => Set<Order>();
        public DbSet<OrderItem> OrderItems => Set<OrderItem>();
        public DbSet<Courier> Couriers => Set<Courier>();
    }
}
