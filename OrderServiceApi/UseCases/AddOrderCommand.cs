using MediatR;
using OrderService.DataAccess.Models;

namespace OrderServiceApi.UseCases
{
    /// <summary>
    /// Команда для создания нового заказа
    /// </summary>
    public record AddOrderCommand(string FullName, string Email, decimal Amount, string PaymentStatus) : IRequest<Order>;
}
