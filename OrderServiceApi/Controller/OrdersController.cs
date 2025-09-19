using MediatR;
using Microsoft.AspNetCore.Mvc;
using OrderService.DataAccess.Models;
using OrderServiceApi.UseCases;

namespace OrderServiceApi.Controllers
{
    [ApiController]
    [Route("orders")]
    public class OrdersController : ControllerBase
    {
        private readonly IMediator _mediator;

        public OrdersController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpPost]
        public async Task<ActionResult<Order>> Add([FromBody] AddOrderCommand command)
        {
            var order = await _mediator.Send(command);
            return CreatedAtAction(nameof(Get), new { id = order.Id }, order);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<Order>> Get(int id)
        {
            var order = await _mediator.Send(new GetOrderQuery(id));
            if (order == null)
                return NotFound();

            return Ok(order);
        }
    }
}
