using AbanPay.Application.Order.Queries.GetOrderById;
using AbanPay.Application.Order.Queries.GetOrdersByAccountIdWithPagination;

namespace AbanPay.Web.Controllers;

[ApiController]
[Route("api/orders")]
public class OrderController(IMediator mediator) : ControllerBase
{
    private readonly IMediator _mediator = mediator;

    [HttpGet]
    public async Task<IActionResult> GetOrdersWithPagination([FromQuery]GetOrdersByAccountIdWithPaginationQuery queryHandler,CancellationToken cancellationToken)
    {

        PaginatedList<GetOrdersByAccountIdWithPaginationDto> res =  await _mediator.Send(queryHandler, cancellationToken);
        
        return Ok(res);
    }

    [HttpGet("{OrderId}")]
    public async Task<IActionResult> GetOrderWithId([FromRoute] GetOrderByIdQuery query,CancellationToken cancellationToken)
    {
        Result<PanelOrder> result = await _mediator.Send(query, cancellationToken);
        
        if (result.Succeeded is not true)
            return ResultMapper.ToActionResult(result,this);

        return Ok(result.Value);
    }

}
