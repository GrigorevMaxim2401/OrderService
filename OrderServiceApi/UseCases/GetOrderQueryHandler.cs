using MediatR;
using Microsoft.EntityFrameworkCore;
using OrderService.DataAccess;
using OrderService.DataAccess.Models;
using OrderServiceApi.Services;

namespace OrderServiceApi.UseCases
{
    /// <summary>
    /// Обработчик запроса GetOrderQuery. Выполняет поиск заказа по Id в базе данных.
    /// </summary>
    public class GetOrderQueryHandler : IRequestHandler<GetOrderQuery, Order?>
    {
        private readonly IDbContext _db;
        /// <summary>
        /// Конструктор с внедрением зависимости DbContext
        /// </summary>
        public GetOrderQueryHandler(IDbContext db)
        {
            _db = db;
        }
        /// <summary>
        /// Обработка запроса. Возвращает заказ по Id или null, если заказ не найден
        /// </summary>
        public async Task<Order?> Handle(GetOrderQuery request, CancellationToken cancellationToken)
        {
            // Валидация входных данных
            if (request == null)
                throw new ArgumentNullException(nameof(request), "Запрос не может быть пустым.");
            if (request.Id <= 0)
                throw new ArgumentException("Id заказа должен быть больше 0.");

            // Получение заказа по Id из базы данных, возвращает null если не найден
            return await _db.Orders.FirstOrDefaultAsync(o => o.Id == request.Id, cancellationToken);
        }
    }
}
