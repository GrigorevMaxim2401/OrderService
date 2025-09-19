using MediatR;
using Microsoft.AspNetCore.Mvc;
using OrderService.DataAccess.Models;
using OrderServiceApi.UseCases;

namespace OrderServiceApi.Controllers
{
    /// <summary>
    /// Контроллер для управления заказами
    /// </summary>
    [ApiController]
    [Route("orders")]
    public class OrdersController : ControllerBase
    {
        private readonly IMediator _mediator;

        /// <summary>
        /// Конструктор с внедрением MediatR
        /// </summary>
        public OrdersController(IMediator mediator)
        {
            _mediator = mediator;
        }

        /// <summary>
        /// Создаёт новый заказ
        /// </summary>
        [HttpPost]
        public async Task<Order> Add([FromBody] AddOrderCommand command)
        {
            // Проверка на null
            if (command == null)
                throw new ArgumentNullException(nameof(command), "Тело запроса не должно быть пустым.");

            // Простая валидация полей
            if (string.IsNullOrWhiteSpace(command.FullName))
                throw new ArgumentException("Поле FullName обязательно для заполнения.");
            if (string.IsNullOrWhiteSpace(command.Email))
                throw new ArgumentException("Поле Email обязательно для заполнения.");
            if (command.Amount <= 0)
                throw new ArgumentException("Сумма заказа должна быть больше 0.");
            if (string.IsNullOrWhiteSpace(command.PaymentStatus))
                throw new ArgumentException("Поле PaymentStatus обязательно для заполнения.");

            return await _mediator.Send(command);
        }

        /// <summary>
        /// Получает заказ по Id
        /// </summary>
        [HttpGet("{id}")]
        public async Task<Order?> Get(int id)
        {
            if (id <= 0)
                throw new ArgumentException("Id заказа должен быть положительным числом.");

            return await _mediator.Send(new GetOrderQuery(id));
        }
    }
}
