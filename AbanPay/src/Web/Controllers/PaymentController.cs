using AbanPay.Application.Payment.Queries.GetPaymentById;
using AbanPay.Application.Payment.Queries.GetPaymentsWithPagination;

namespace AbanPay.Web.Controllers;

[ApiController]
[Route("api/payments")]
public class PaymentController(IMediator mediator) : ControllerBase
{
    private readonly IMediator _mediator = mediator;

    [HttpGet("{PaymentId}")]
    public async Task<IActionResult> GetPaymentById([FromRoute] GetPaymentByIdQuery query,
        CancellationToken cancellationToken)
    {
        Result<PanelPayment?> result = await _mediator.Send(query, cancellationToken);

        if (result.Succeeded is not true)
            return ResultMapper.ToActionResult(result, this);

        return Ok(result.Value);
    }

    [HttpGet]
    public async Task<IActionResult> GetPaymentsWithPagination([FromQuery] GetPaymentsWithPaginationQuery query,
        CancellationToken cancellationToken)
    {
        return Ok(await _mediator.Send(query, cancellationToken));
    }
}
