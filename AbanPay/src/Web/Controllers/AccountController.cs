using AbanPay.Application.Account.Queries.GetAccountById;
using AbanPay.Application.Account.Queries.GetAccounts;
using AbanPay.Application.Common.DTOs.Account;
using AbanPay.Application.Common.DTOs.Base;

namespace AbanPay.Web.Controllers;

[ApiController]
[Route("api/accounts")]
public class AccountController(IMediator mediator) : ControllerBase
{
    private readonly IMediator _mediator = mediator ?? throw new ArgumentNullException(nameof(mediator));

    [HttpGet("{AccountId}")]
    public async Task<IActionResult> GetAccountById([FromRoute] GetAccountByIdQuery query,
        CancellationToken cancellationToken)
    {
        Result<AccountIncludeProfileDto> result = await _mediator.Send(query, cancellationToken);

        if (result.Succeeded is not true) 
            return ResultMapper.ToActionResult(result, this);

        return Ok(result.Value);
    }

    [HttpGet]
    public async Task<IActionResult> GetAccountsWithPagination([FromQuery] GetAccountsQuery query,
        CancellationToken cancellationToken)
    {
        return Ok(await _mediator.Send(query, cancellationToken));
    }
}
