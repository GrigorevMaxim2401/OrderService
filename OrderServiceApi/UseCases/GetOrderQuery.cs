using MediatR;
using OrderService.DataAccess.Models;

namespace OrderServiceApi.UseCases
{
    /// <summary>
    /// Команда запроса заказа по Id. Используется с MediatR для получения заказа из базы данных.
    /// </summary>
    public record GetOrderQuery(int Id) : IRequest<Order?>;
}
