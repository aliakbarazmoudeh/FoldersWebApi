using AbanPay.Application.Common.DTOs;
using AbanPay.Application.Common.DTOs.Transaction;
using AbanPay.Application.Transaction.Queries.GetTransactionByAccountId;
using AbanPay.Application.Transaction.Queries.GetTransactionById;
using AbanPay.Application.Transaction.Queries.GetTransactions;

namespace AbanPay.Web.Controllers;

[ApiController]
[Route("api/transactions")]
public class TransactionController(IMediator mediator) : ControllerBase
{
    private readonly IMediator _mediator = mediator;

    [HttpGet]
    public async Task<IActionResult> GetTransactionsWithPagination(
        [FromQuery] GetTransactionsQuery query, CancellationToken cancellationToken)
    {
        PaginatedList<GetTransactionsQueryDto> result = await _mediator.Send(query, cancellationToken);

        return Ok(result);
    }


    [HttpGet("{TransactionId}")]
    public async Task<IActionResult> GetTransactionById([FromRoute] GetTransactionByIdQuery query,
        CancellationToken cancellationToken)
    {
        Result<GetTransactionByIdDto?> result = await _mediator.Send(query, cancellationToken);

        if (result.Succeeded is not true)
            return ResultMapper.ToActionResult(result, this);

        return Ok(result.Value);
    }

    [HttpGet("by-account")]
    public async Task<IActionResult> GetTransactionsByAccountId([FromQuery] GetTransactionByAccountIdQuery query,
        CancellationToken cancellationToken)
    {
        return Ok(await _mediator.Send(query, cancellationToken));
    }

}
