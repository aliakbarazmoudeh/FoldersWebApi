using AbanPay.Application.Common.Enums;

namespace AbanPay.Application.Reservation.Queries.GetReservationById;

public class GetReservationByIdQueryHandler(IApplicationDbContext context)
    : IRequestHandler<GetReservationByIdQuery, Result<PanelReservation?>>
{
    private readonly IApplicationDbContext _context = context ?? throw new ArgumentNullException(nameof(context));

    public async Task<Result<PanelReservation?>> Handle(GetReservationByIdQuery request,
        CancellationToken cancellationToken)
    {
        PanelReservation? reservation = await _context.PanelReservations
            .Include(p => p.Account)
            .Include(reservation => reservation.Order)
            .Include(reservation => reservation.Session)
            .FirstOrDefaultAsync(x => x.Id == request.ReservationId, cancellationToken);

        if (reservation is null)
            return Result<PanelReservation?>.Failure(["No Reservation found with this id"],ResultErrorType.NotFound);
        
        return Result<PanelReservation?>.Success(reservation);
    }
}
