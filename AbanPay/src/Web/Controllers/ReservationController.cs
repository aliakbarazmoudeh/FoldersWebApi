using AbanPay.Application.Reservation.Commands.DeleteReservationById;
using AbanPay.Application.Reservation.Commands.UpdateReservationById;
using AbanPay.Application.Reservation.Queries.GetReservationById;
using AbanPay.Application.Reservation.Queries.GetReservations;
using AbanPay.Application.Reservation.Queries.GetReservationsByAccountId;

namespace AbanPay.Web.Controllers;

[ApiController]
[Route("api/reservations")]
public class ReservationController(IMediator mediator) : ControllerBase
{
    private readonly IMediator _mediator = mediator ?? throw new ArgumentNullException(nameof(mediator));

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
    
    [HttpPut("{ReservationId}")]
    public async Task<IActionResult> UpdateReservationById([FromRoute] UpdateReservationByIdCommand query,
        CancellationToken cancellationToken)
    {
        Result result = await _mediator.Send(query, cancellationToken);
    
        if (result.Succeeded is false)
            return ResultMapper.ToActionResult(result, this);
    
        return Ok(new {msg = "reservation updated successfully"});
    }
    
    [HttpDelete("{ReservationId}")]
    public async Task<IActionResult> GetReservationById([FromRoute] DeleteReservationByIdCommand query,
        CancellationToken cancellationToken)
    {
        Result result = await _mediator.Send(query, cancellationToken);
    
        if (result.Succeeded is false)
            return ResultMapper.ToActionResult(result, this);
    
        return Ok(new {msg = "reservation deleted successfully"});
    }
}
