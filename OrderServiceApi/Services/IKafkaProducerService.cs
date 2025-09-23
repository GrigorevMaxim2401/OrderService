using Confluent.Kafka;
using System.Text.Json;

namespace OrderServiceApi.Services
{
    /// <summary>
    /// Интерфейс для Kafka Producer сервиса
    /// </summary>
    public interface IKafkaProducerService
    {
        /// <summary>
        /// Отправка события о создании заказа в Kafka
        /// </summary>
        Task ProduceOrderCreatedAsync(object message, CancellationToken cancellationToken = default);
    }
    /// <summary>
    /// Реализация Kafka Producer сервиса для OrderService
    /// </summary>
    public class KafkaProducerService : IKafkaProducerService, IDisposable
    {
        private readonly IProducer<Null, string> _producer;
        /// <summary>
        /// Конструктор с настройкой Kafka Producer
        /// </summary>
        public KafkaProducerService()
        {
            // Конфигурация Kafka Producer с указанием сервера
            var config = new ProducerConfig { BootstrapServers = "localhost:9092" };
            _producer = new ProducerBuilder<Null, string>(config).Build();
        }
        /// <summary>
        /// Сериализация сообщения и отправка в топик "order_created"
        /// </summary>
        public async Task ProduceOrderCreatedAsync(object message, CancellationToken cancellationToken = default)
        {
            // Сериализация сообщения в JSON и отправка в топик "order_created"
            var json = JsonSerializer.Serialize(message);
            await _producer.ProduceAsync("order_created", new Message<Null, string> { Value = json }, cancellationToken);
        }
        /// <summary>
        /// Освобождение ресурсов Kafka Producer
        /// </summary>
        public void Dispose()
        {
            _producer.Dispose();
        }
    }
}
