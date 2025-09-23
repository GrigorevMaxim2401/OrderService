using Microsoft.EntityFrameworkCore;
using OrderService.DataAccess.Models;
using OrderService.DataAccess.Configurations;

namespace OrderService.DataAccess
{
    /// <summary>
    /// Основной DbContext для OrderService, реализует интерфейс IDbContext
    /// </summary>
    public class AppDbContext : DbContext, IDbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        /// <summary>
        /// Набор сущностей Order
        /// </summary>
        public DbSet<Order> Orders { get; set; } = null!;

        /// <summary>
        /// Применяем конфигурацию моделей при создании модели EF
        /// </summary>
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.ApplyConfiguration(new OrderConfiguration());
        }
    }
}
