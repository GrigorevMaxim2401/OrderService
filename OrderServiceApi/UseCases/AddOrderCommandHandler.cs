using Confluent.Kafka;
using MediatR;
using Microsoft.Extensions.Logging;
using OrderService.DataAccess;
using OrderService.DataAccess.Models;
using System.Text.Json;
using OrderServiceApi.Services;

namespace OrderServiceApi.UseCases
{
    /// <summary>
    /// Обработчик команды AddOrderCommand, создаёт заказ в базе данных и отправляет событие в Kafka.
    /// </summary>
    public class AddOrderCommandHandler : IRequestHandler<AddOrderCommand, Order>
    {
        private readonly IDbContext _db;
        private readonly ILogger<AddOrderCommandHandler> _logger;
        private readonly IKafkaProducerService _kafkaProducer;
        /// <summary>
        /// Конструктор с внедрением зависимостей: контекст БД, логгер и Kafka продюсер.
        /// </summary>
        public AddOrderCommandHandler(IDbContext db, ILogger<AddOrderCommandHandler> logger, IKafkaProducerService kafkaProducer)
        {
            _db = db;
            _logger = logger;
            _kafkaProducer = kafkaProducer;
        }
        /// <summary>
        /// Создаёт новый заказ, сохраняет его в БД и отправляет событие в Kafka.
        /// </summary>
        public async Task<Order> Handle(AddOrderCommand request, CancellationToken cancellationToken)
        {
            // Валидация входных данных
            if (request == null)
                throw new ArgumentNullException(nameof(request), "Данные заказа не могут быть пустыми.");
            if (string.IsNullOrWhiteSpace(request.FullName))
                throw new ArgumentException("Поле FullName обязательно для заполнения.");
            if (string.IsNullOrWhiteSpace(request.Email))
                throw new ArgumentException("Поле Email обязательно для заполнения.");
            if (request.Amount <= 0)
                throw new ArgumentException("Сумма заказа должна быть больше 0.");
            if (string.IsNullOrWhiteSpace(request.PaymentStatus))
                throw new ArgumentException("Статус оплаты обязателен.");

            // Создаём новый объект заказа
            var order = new Order
            {
                FullName = request.FullName,
                Email = request.Email,
                Amount = request.Amount,
                PaymentStatus = request.PaymentStatus
            };

            // Добавляем заказ в БД
            _db.Orders.Add(order);
            await _db.SaveChangesAsync(cancellationToken);

            // Логируем
            _logger.LogInformation(
                "Создан заказ ID={Id}, сумма={Amount}, статус={Status}",
                order.Id, order.Amount, order.PaymentStatus
            );

            // Отправляем событие в Kafka
            await _kafkaProducer.ProduceOrderCreatedAsync(new
            {
                order.Id,
                order.FullName,
                order.Amount,
                order.PaymentStatus
            }, cancellationToken);

            _logger.LogInformation("Отправлено событие OrderCreated в Kafka для заказа ID={Id}", order.Id);

            return order;
        }
    }
}
