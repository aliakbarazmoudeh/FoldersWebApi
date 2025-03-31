using AbanPay.Application.Reservation.Queries.GetReservationById;
using AbanPay.Application.Reservation.Queries.GetReservations;
using AbanPay.Application.Reservation.Queries.GetReservationsByAccountId;
using AbanPay.Infrastructure.Data.Repository;
using AutoMapper;

namespace AbanPay.Web.Controllers;

[ApiController]
[Route("api/reservations")]
public class ReservationController(IMediator mediator, IApplicationDbContext context,IMapper mapper, ReservationRepository reservationRepository) : ControllerBase
{
    private readonly IMediator _mediator = mediator ?? throw new ArgumentNullException(nameof(mediator));
    private readonly IApplicationDbContext _context = context ?? throw new ArgumentNullException(nameof(context));
    private readonly IMapper _mapper = mapper;
    private readonly ReservationRepository _reservationRepository = reservationRepository ?? throw new ArgumentNullException(nameof(reservationRepository));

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
}
