using MediatR;
using Microsoft.EntityFrameworkCore;
using OrderService.DataAccess;
using OrderService.DataAccess.Models;

namespace OrderServiceApi.UseCases
{
    public class GetOrderQueryHandler : IRequestHandler<GetOrderQuery, Order?>
    {
        private readonly AppDbContext _db;

        public GetOrderQueryHandler(AppDbContext db)
        {
            _db = db;
        }

        public async Task<Order?> Handle(GetOrderQuery request, CancellationToken cancellationToken)
        {
            return await _db.Orders.FirstOrDefaultAsync(o => o.Id == request.Id, cancellationToken);
        }
    }
}
