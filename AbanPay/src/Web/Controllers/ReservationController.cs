using AbanPay.Application.Reservation.Commands.CreateReservation;
using AbanPay.Application.Reservation.Queries.GetOffDates;
using AbanPay.Application.Reservation.Queries.GetOffSessionsByDay;
using AbanPay.Application.Reservation.Queries.GetReservationById;
using AbanPay.Application.Reservation.Queries.GetReservations;
using AbanPay.Application.Reservation.Queries.GetReservationsByAccountId;

namespace AbanPay.Web.Controllers;

[ApiController]
[Route("api/reservations")]
public class ReservationController(IMediator mediator) : ControllerBase
{
    private readonly IMediator _mediator = mediator ?? throw new ArgumentNullException(nameof(mediator));


    // Todo: Update GetReservationById (include Panel_Sessions, Panel_Orders, Panel_Account)


    [HttpGet]
    public async Task<IActionResult> GetReservationsWithPagination(
        [FromQuery] GetReservationsQuery request, CancellationToken cancellationToken)
    {
        return Ok(await _mediator.Send(request, cancellationToken));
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

    [HttpGet("by-account")]
    public async Task<IActionResult> GetReservationsByAccountId([FromQuery] GetReservationsByAccountIdQuery query,
        CancellationToken cancellationToken)
    {
        return Ok(await _mediator.Send(query, cancellationToken));
    }

    [HttpPost]
    public async Task<IActionResult> CreateReservation([FromBody] CreateReservationCommand command,
        CancellationToken cancellationToken)
    {
        Result result = await _mediator.Send(command, cancellationToken);
        if (result.Succeeded is false)
            return ResultMapper.ToActionResult(result, this);

        return Ok(new { msg = "reservation created successfully" });
    }

    // Returns all off dates
    [HttpGet("off-dates")]
    public async Task<IActionResult> GetOffDates(GetOffDatesQuery request, CancellationToken cancellationToken) =>
        Ok(await _mediator.Send(request, cancellationToken));

    // Returns all type of sessions, available and unavailable
    [HttpGet("sessions")]
    public async Task<IActionResult> GetSessionsByDay([FromBody]GetSessionsByDayQuery request, CancellationToken cancellationToken) =>
        Ok(await _mediator.Send(request, cancellationToken));
}
