using Microsoft.AspNetCore.Mvc;
using AbanPay.Application.Common.Models;
using AbanPay.Application.Order.Queries.GetOrderById;
using AbanPay.Application.Order.Queries.GetOrdersByAccountIdWithPagination;
using AbanPay.Domain.Entities;

namespace AbanPay.Web.Controllers;

[ApiController]
[Route("api/orders")]
public class OrderController(IMediator mediator) : ControllerBase
{
    private readonly IMediator _mediator = mediator;

    [HttpGet]
    public async Task<IActionResult> GetOrdersWithPagination([FromQuery]GetOrdersByAccountIdWithPaginationQuery query)
    {
        // if (query.AccountId is null) 
        //     return BadRequest(new { msg = "Account id is required" });
        
        PaginatedList<PanelOrder>? accountOrders = await _mediator.Send(query);

        if (accountOrders is null)
            return NotFound(new { msg = "there is no order with this account Id" });
        
        return Ok(accountOrders);
    }

    [HttpGet("{OrderId}")]
    public async Task<IActionResult> GetOrderWithId([FromRoute] GetOrderByIdQuery query)
    {
        PanelOrder? order = await _mediator.Send(query);
        if (order is not null)
        {
            return Ok(order);
        }

        return NotFound(new { msg = "there is no order with this id" });
    }

}
