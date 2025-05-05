using AbanPay.Application.DTOs.Transaction;
using AbanPay.Application.Transaction.Commands.DeleteTransactionById;
using AbanPay.Application.Transaction.Commands.UpdateTransactionById;
using AbanPay.Application.Transaction.Queries.GetTransactionByAccountId;
using AbanPay.Application.Transaction.Queries.GetTransactionById;
using AbanPay.Application.Transaction.Queries.GetTransactions;

namespace AbanPay.Web.Controllers;

[ApiController]
[Route("api/transactions")]
public class TransactionController(IMediator mediator) : ControllerBase
{
    private readonly IMediator _mediator = mediator ?? throw new ArgumentNullException(nameof(mediator));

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
    
    
    [HttpPut("{TransactionId}")]
    public async Task<IActionResult> GetTransactionById([FromRoute] UpdateTransactionByIdCommand query,
        CancellationToken cancellationToken)
    {
        Result result = await _mediator.Send(query, cancellationToken);
    
        if (result.Succeeded is not true)
            return ResultMapper.ToActionResult(result, this);
    
        return Ok(new {msg = "transaction updated successfully"});
    }
    
    [HttpDelete("{TransactionId}")]
    public async Task<IActionResult> GetTransactionById([FromRoute] DeleteTransactionByIdCommand query,
        CancellationToken cancellationToken)
    {
        Result result = await _mediator.Send(query, cancellationToken);
    
        if (result.Succeeded is not true)
            return ResultMapper.ToActionResult(result, this);
    
        return Ok(new {msg = "transaction deleted successfully"});
    }

}
