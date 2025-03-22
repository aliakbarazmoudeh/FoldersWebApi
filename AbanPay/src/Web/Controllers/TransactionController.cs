using AbanPay.Application.Transaction.Queries.GetTransactionById;
using AbanPay.Application.Transaction.Queries.GetTransactionsWithPagination;

namespace AbanPay.Web.Controllers;

[ApiController]
[Route("api/transactions")]
public class TransactionController(IMediator mediator) : ControllerBase
{
    private readonly IMediator _mediator = mediator;

    [HttpGet]
    public async Task<PaginatedList<PanelTransaction>> GetTransactionsWithPagination(
        [FromQuery] GetTransactionsWithPaginationQuery query, CancellationToken cancellationToken)
    {
        return await _mediator.Send(query, cancellationToken);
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
}
