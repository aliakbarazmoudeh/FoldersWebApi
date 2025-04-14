using AbanPay.Application.Common.DTOs.Order;
using AbanPay.Application.Wallet.Queries.GetWallets;
using AbanPay.Application.Wallet.Queries.GetWalletsByAccountId;

namespace AbanPay.Web.Controllers;

[Route("api/wallets")]
[ApiController]
public class WalletController(IMediator mediator) : ControllerBase
{
    private readonly IMediator _mediator = mediator ?? throw new ArgumentNullException(nameof(mediator));

    [HttpGet]
    public async Task<IActionResult> GetWallets([FromQuery] GetWalletsQuery query, CancellationToken cancellationToken)
    {
        return Ok(await _mediator.Send(query, cancellationToken));
    }

    [HttpGet("{AccountId}")]
    public async Task<IActionResult> GetWalletsByAccountId([FromRoute] GetWalletsByAccountIdQuery request,
        CancellationToken cancellationToken)
    {
        return Ok(await _mediator.Send(request, cancellationToken));
    }
}
