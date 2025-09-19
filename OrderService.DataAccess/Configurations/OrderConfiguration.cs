using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using OrderService.DataAccess.Models;

namespace OrderService.DataAccess.Configurations
{
    /// <summary>
    /// Конфигурация сущности Order для EF Core, определяет таблицу, ключи и свойства
    /// </summary>
    public class OrderConfiguration : IEntityTypeConfiguration<Order>
    {
        public void Configure(EntityTypeBuilder<Order> builder)
        {
            builder.ToTable("orders");
            // Первичный ключ
            builder.HasKey(o => o.Id);

            // Настройка свойств с ограничениями
            builder.Property(o => o.FullName).IsRequired().HasMaxLength(200);
            builder.Property(o => o.Email).IsRequired().HasMaxLength(200);
            builder.Property(o => o.Amount).IsRequired().HasColumnType("decimal(18,2)");
            builder.Property(o => o.PaymentStatus).IsRequired().HasMaxLength(50);
        }
    }

}
