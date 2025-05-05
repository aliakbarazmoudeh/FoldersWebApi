using AbanPay.Application.DTOs.Order;
using AbanPay.Application.Order.Commands.DeleteOrderById;
using AbanPay.Application.Order.Commands.UpdateOrderById;
using AbanPay.Application.Order.Queries.GetOrderById;
using AbanPay.Application.Order.Queries.GetOrders;
using AbanPay.Application.Order.Queries.GetOrdersByAccountId;

namespace AbanPay.Web.Controllers;

[ApiController]
[Route("api/orders")]
public class OrderController(IMediator mediator,IApplicationDbContext context) : ControllerBase
{
    private readonly IMediator _mediator = mediator ?? throw new ArgumentNullException(nameof(mediator));
    private readonly IApplicationDbContext _context = context ?? throw new ArgumentNullException(nameof(context));

    [HttpGet]
    public async Task<IActionResult> GetOrdersWithPagination(
        [FromQuery] GetOrdersQuery queryHandler, CancellationToken cancellationToken)
    {
        PaginatedList<GetOrdersDto> res = await _mediator.Send(queryHandler, cancellationToken);

        return Ok(res);
    }

    [HttpGet("by-account")]
    public async Task<IActionResult> GetOrdersByAccountId(
        [FromQuery] GetOrdersByAccountIdQuery queryHandler, CancellationToken cancellationToken)
    {
        Result<PaginatedList<PanelOrder>> result = await _mediator.Send(queryHandler, cancellationToken);

        if (result.Succeeded is not true)
            return ResultMapper.ToActionResult(result, this);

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

    [HttpPut("{OrderId}")]
    public async Task<IActionResult> UpdateOrderById([FromBody] UpdateOrderByIdCommand command,
        CancellationToken cancellationToken)
    {
        Result result = await _mediator.Send(command, cancellationToken);
        
        if (result.Succeeded is not true)
            return ResultMapper.ToActionResult(result, this);
        
        return Ok(new {msg = "order updated to new information's successfully"}) ;
    }
    [HttpDelete("{OrderId}")]
    public async Task<IActionResult> DeleteOrderById([FromBody] DeleteOrderByIdCommand command,
        CancellationToken cancellationToken)
    {
        Result result = await _mediator.Send(command, cancellationToken);
        
        if (result.Succeeded is not true)
            return ResultMapper.ToActionResult(result, this);
        
        return Ok(new {msg = "order deleted successfully"});
    }
}
