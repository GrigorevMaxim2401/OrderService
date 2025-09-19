using MediatR;
using OrderService.DataAccess.Models;

namespace OrderServiceApi.UseCases
{
    /// <summary>
    ///  оманда запроса заказа по Id. »спользуетс€ с MediatR дл€ получени€ заказа из базы данных.
    /// </summary>
    public record GetOrderQuery(int Id) : IRequest<Order?>;
}
