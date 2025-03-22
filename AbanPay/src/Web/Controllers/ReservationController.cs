using AbanPay.Application.Reservation.Queries.GetReservationById;
using AbanPay.Application.Reservation.Queries.GetReservationsWithPagination;

namespace AbanPay.Web.Controllers;

[ApiController]
[Route("api/reservations")]
public class ReservationController(IMediator mediator) : ControllerBase
{
    private readonly IMediator _mediator = mediator;

    [HttpGet]
    public async Task<PaginatedList<PanelReservation>> GetReservationsWithPagination(
        [FromQuery] GetReservationsWithPaginationQuery request, CancellationToken cancellationToken)
    {
        return await _mediator.Send(request, cancellationToken);
    }

    [HttpGet("{ReservationId}")]
    public async Task<IActionResult> GetReservationById([FromRoute] GetReservationByIdQuery query,
        CancellationToken cancellationToken)
    {
        Result<PanelReservation?> result = await _mediator.Send(query, cancellationToken);

        if (result.Succeeded is false)
            return ResultMapper.ToActionResult(result, this);

        return Ok(result.Value);
    }
}
