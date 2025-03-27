using AbanPay.Application.Common.DTOs.Reservation;

namespace AbanPay.Application.Reservation.Queries.GetReservations;

public class GetReservationsQueryHandler(IApplicationDbContext context, IMapper mapper)
    : IRequestHandler<GetReservationsQuery, PaginatedList<GetReservationsQueryDto>>
{
    private readonly IApplicationDbContext _context = context ?? throw new ArgumentNullException(nameof(context));
    private readonly IMapper _mapper = mapper ?? throw new ArgumentNullException(nameof(mapper));

    public async Task<PaginatedList<GetReservationsQueryDto>> Handle(GetReservationsQuery request,
        CancellationToken cancellationToken)
    {
        
        int reservationsTotalNumber = await _context.PanelReservations.CountAsync(cancellationToken);

        List<PanelReservation> reservations = await _context.PanelReservations
            .Skip((request.PageNumber - 1) * request.PageSize)
            .Take(request.PageSize)
            .Include(x => x.Account!.PanelProfile)
            .Include(x => x.Account!.PanelTelegramuser)
            .OrderByDescending(p => p.CreatedAt)
            .ToListAsync(cancellationToken);

        List<GetReservationsQueryDto> mappedReservations =
            _mapper.Map<List<GetReservationsQueryDto>>(reservations);


        return new PaginatedList<GetReservationsQueryDto>(mappedReservations,reservationsTotalNumber,request.PageNumber,request.PageSize);
    }
}
