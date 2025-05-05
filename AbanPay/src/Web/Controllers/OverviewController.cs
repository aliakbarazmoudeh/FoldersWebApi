using AbanPay.Application.DTOs.Overview;
using AbanPay.Application.Overview.Queries;
using AutoMapper;

namespace AbanPay.Web.Controllers;

[Route("api/overview")]
[ApiController]
public class OverviewController(IMediator mediator) : ControllerBase
{
    private readonly IMediator _mediator = mediator ?? throw new ArgumentNullException(nameof(mediator));

    [HttpGet]
    [ProducesResponseType(typeof(GetOverviewDto), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetOverview(CancellationToken cancellationToken)
    {
        return Ok(await _mediator.Send(new GetOverviewQuery(), cancellationToken));
    }
}
