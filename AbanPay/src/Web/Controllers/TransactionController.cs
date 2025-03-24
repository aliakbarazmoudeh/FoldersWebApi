using AbanPay.Application.Common.DTOs;
using AbanPay.Application.Order.Queries.GetOrdersByAccountIdWithPagination;
using AbanPay.Application.Transaction.Queries.GetTransactionByAccountId;
using AbanPay.Application.Transaction.Queries.GetTransactionById;
using AbanPay.Application.Transaction.Queries.GetTransactionsWithPagination;

namespace AbanPay.Web.Controllers;

[ApiController]
[Route("api/transactions")]
public class TransactionController(IMediator mediator) : ControllerBase
{
    private readonly IMediator _mediator = mediator;

    [HttpGet]
    public async Task<IActionResult> GetTransactionsWithPagination(
        [FromQuery] GetTransactionsWithPaginationQuery query, CancellationToken cancellationToken)
    {
        PaginatedList<GetTransactionsWithPaginationDto> result = await _mediator.Send(query, cancellationToken);

        return Ok(result);
    }


    [HttpGet("{TransactionId}")]
    public async Task<IActionResult> GetTransactionById([FromRoute] GetTransactionByIdQuery query,
        CancellationToken cancellationToken)
    {
        Result<PanelTransaction?> result = await _mediator.Send(query, cancellationToken);

        if (result.Succeeded is not true)
            return ResultMapper.ToActionResult(result, this);

        return Ok(result.Value);
    }

    [HttpGet("by-account")]
    public async Task<IActionResult> GetTransactionsByAccountId(GetTransactionByAccountIdQuery query,
        CancellationToken cancellationToken)
    {
        return Ok(await _mediator.Send(query, cancellationToken));
    }

}
