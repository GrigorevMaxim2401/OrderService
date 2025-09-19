using Microsoft.EntityFrameworkCore;
using OrderService.DataAccess.Models;
using OrderService.DataAccess.Configurations;

namespace OrderService.DataAccess
{
    public class AppDbContext : DbContext, IDbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        public DbSet<Order> Orders { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.ApplyConfiguration(new OrderConfiguration());
        }
    }
}
