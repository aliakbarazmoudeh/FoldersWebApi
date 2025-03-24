using AbanPay.Application.Common.DTOs;
using AbanPay.Application.Order.Queries.GetOrderById;
using AbanPay.Application.Order.Queries.GetOrdersByAccountIdWithPagination;
using AbanPay.Application.Order.Queries.GetOrdersWithPagination;

namespace AbanPay.Web.Controllers;

[ApiController]
[Route("api/orders")]
public class OrderController(IMediator mediator) : ControllerBase
{
    private readonly IMediator _mediator = mediator ?? throw new ArgumentNullException(nameof(mediator));

    [HttpGet]
    public async Task<IActionResult> GetOrdersWithPagination(
        [FromQuery] GetOrdersWithPaginationQuery queryHandler, CancellationToken cancellationToken)
    {
        PaginatedList<GetOrdersIncludeProductDto>
            res = await _mediator.Send(queryHandler, cancellationToken);
    
        return Ok(res);
    }

    [HttpGet("by-account")]
    public async Task<IActionResult> GetOrdersByAccountId(
        [FromQuery] GetOrdersByAccountIdWithPaginationQuery queryHandler, CancellationToken cancellationToken)
    {
        Result<PaginatedList<PanelOrder>> result = await _mediator.Send(queryHandler, cancellationToken); 
        
        if (result.Succeeded is not true)
            return ResultMapper.ToActionResult(result,this);
        
        return Ok(result.Value);
    }

    [HttpGet("{OrderId}")]
    public async Task<IActionResult> GetOrderWithId([FromRoute] GetOrderByIdQuery query,
        CancellationToken cancellationToken)
    {
        Result<PanelOrder> result = await _mediator.Send(query, cancellationToken);

        if (result.Succeeded is not true)
            return ResultMapper.ToActionResult(result, this);

        return Ok(result.Value);
    }
}
