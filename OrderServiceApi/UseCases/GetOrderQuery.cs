using MediatR;
using OrderService.DataAccess.Models;

namespace OrderServiceApi.UseCases
{
    public record GetOrderQuery(int Id) : IRequest<Order?>;
}
