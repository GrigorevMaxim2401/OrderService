using MediatR;
using OrderService.DataAccess.Models;

namespace OrderServiceApi.UseCases
{
    public record AddOrderCommand(string FullName, string Email, decimal Amount, string PaymentStatus) : IRequest<Order>;
}
