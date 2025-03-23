using AbanPay.Application.Bank.Commands.CreateBank;
using AbanPay.Application.Bank.Commands.UpdateBank;
using AbanPay.Application.Bank.Queries.GetBankById;
using AbanPay.Application.Bank.Queries.GetBanksWithPagination;


namespace AbanPay.Web.Controllers;

[ApiController]
[Route("api/banks")]
public class BanksController(IMediator mediator)
    : ControllerBase
{
    private readonly IMediator _mediator = mediator;

    [HttpGet("{BankId}")]
    public async Task<IActionResult> GetBankById([FromRoute] GetBankByIdQuery query,
        CancellationToken cancellationToken)
    {
        Result<PanelBank> result = await _mediator.Send(query, cancellationToken);

        if (result.Succeeded is not true)
            return ResultMapper.ToActionResult(result, this);

        return Ok(result.Value);
    }

    [HttpGet]
    public async Task<IActionResult> GetBanksWithPagination([FromQuery] GetBanksWithPaginationQuery query)
    {
        return Ok(await _mediator.Send(query));
    }

    [HttpPost]
    public async Task<IActionResult> CreateBank([FromBody] CreateBankCommand command,
        CancellationToken cancellationToken)
    {
        Result result = await _mediator.Send(command, cancellationToken);

        if (result.Succeeded is not true)
            return ResultMapper.ToActionResult(result, this);

        return Ok(new { msg = "bank created successfully" });
    }

    [HttpPut]
    public async Task<IActionResult> UpdateBank([FromBody] UpdateBankCommand command,
        CancellationToken cancellationToken)
    {
        Result result = await _mediator.Send(command, cancellationToken);

        if (result.Succeeded is false)
            return ResultMapper.ToActionResult(result, this);

        return Ok(new { msg = "bank updated successfully" });
    }
}
