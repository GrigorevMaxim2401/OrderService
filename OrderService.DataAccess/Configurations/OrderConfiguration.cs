using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using OrderService.DataAccess.Models;

namespace OrderService.DataAccess.Configurations
{
    public class OrderConfiguration : IEntityTypeConfiguration<Order>
    {
        public void Configure(EntityTypeBuilder<Order> builder)
        {
            builder.ToTable("orders");
            builder.HasKey(o => o.Id);
            builder.Property(o => o.FullName).IsRequired().HasMaxLength(200);
            builder.Property(o => o.Email).IsRequired().HasMaxLength(200);
            builder.Property(o => o.Amount).IsRequired().HasColumnType("decimal(18,2)");
            builder.Property(o => o.PaymentStatus).IsRequired().HasMaxLength(50);
        }
    }
}
