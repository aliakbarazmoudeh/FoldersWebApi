using AbanPay.Application.Profiles;

namespace AbanPay.Application.Reservation.Queries.GetReservationsByAccountId;

public class GetReservationsByAccountIdQueryHandler(IApplicationDbContext context)
    : IRequestHandler<GetReservationsByAccountIdQuery, PaginatedList<PanelReservation>>
{
    private readonly IApplicationDbContext _context = context ?? throw new ArgumentNullException(nameof(context));

    public async Task<PaginatedList<PanelReservation>> Handle(GetReservationsByAccountIdQuery request,
        CancellationToken cancellationToken)
    {
        return await _context.PanelReservations
            .Where(p => p.AccountId == request.AccountId)
            .PaginatedListAsync(request.PageNumber, request.PageSize);
    }
}
