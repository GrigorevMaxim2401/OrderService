using Confluent.Kafka;
using MediatR;
using Microsoft.Extensions.Logging;
using OrderService.DataAccess;
using OrderService.DataAccess.Models;
using System.Text.Json;

namespace OrderServiceApi.UseCases
{
    public class AddOrderCommandHandler : IRequestHandler<AddOrderCommand, Order>
    {
        private readonly AppDbContext _db;
        private readonly ILogger<AddOrderCommandHandler> _logger;
        private readonly IProducer<Null, string> _producer;

        public AddOrderCommandHandler(AppDbContext db, ILogger<AddOrderCommandHandler> logger)
        {
            _db = db;
            _logger = logger;

            var config = new ProducerConfig
            {
                BootstrapServers = "localhost:9092"
            };
            _producer = new ProducerBuilder<Null, string>(config).Build();
        }

        public async Task<Order> Handle(AddOrderCommand request, CancellationToken cancellationToken)
        {
            var order = new Order
            {
                FullName = request.FullName,
                Email = request.Email,
                Amount = request.Amount,
                PaymentStatus = request.PaymentStatus
            };

            _db.Orders.Add(order);
            await _db.SaveChangesAsync(cancellationToken);

            _logger.LogInformation("Создан заказ ID={Id}, сумма={Amount}, статус={Status}", order.Id, order.Amount, order.PaymentStatus);

            var message = JsonSerializer.Serialize(new
            {
                order.Id,
                order.FullName,
                order.Amount,
                order.PaymentStatus
            });

            await _producer.ProduceAsync("order_created", new Message<Null, string> { Value = message }, cancellationToken);
            _logger.LogInformation("Отправлено событие OrderCreated в Kafka для заказа ID={Id}", order.Id);

            return order;
        }
    }
}
