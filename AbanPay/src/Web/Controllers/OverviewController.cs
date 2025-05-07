using AbanPay.Application.DTOs.Overview;
using AbanPay.Application.Overview.Queries;
using AbanPay.Domain.Enums;
using AutoMapper;
using Microsoft.EntityFrameworkCore;

namespace AbanPay.Web.Controllers;

[Route("api/overview")]
[ApiController]
public class OverviewController(IMediator mediator, IApplicationDbContext context) : ControllerBase
{
    private readonly IMediator _mediator = mediator ?? throw new ArgumentNullException(nameof(mediator));

    [HttpGet]
    [ProducesResponseType(typeof(GetOverviewDto), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetOverview(CancellationToken cancellationToken)
    {
        return Ok(await _mediator.Send(new GetOverviewQuery(), cancellationToken));
    }

    [HttpGet("iri/temporary")]
    public async Task<IActionResult> GetIriTemporaryOverview(CancellationToken cancellationToken)
    {
        return Ok(
            await context.PanelOrders
                .Where(order => order.Status == (int)OrderStatus.Completed && order.Lock == true)
                .ToListAsync(cancellationToken)
        );
    }
}
