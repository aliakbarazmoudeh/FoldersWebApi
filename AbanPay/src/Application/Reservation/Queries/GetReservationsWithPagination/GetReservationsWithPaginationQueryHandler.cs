using AbanPay.Application.Common.DTOs;
using Microsoft.Extensions.Logging;

namespace AbanPay.Application.Reservation.Queries.GetReservationsWithPagination;

public class GetReservationsWithPaginationQueryHandler(IApplicationDbContext context, IMapper mapper,ILogger<GetReservationsWithPaginationQueryHandler> logger)
    : IRequestHandler<GetReservationsWithPaginationQuery, PaginatedList<ReservationDto>>
{
    private readonly IApplicationDbContext _context = context ?? throw new ArgumentNullException(nameof(context));
    private readonly IMapper _mapper = mapper ?? throw new ArgumentNullException(nameof(mapper));
    private readonly ILogger<GetReservationsWithPaginationQueryHandler> _logger = logger ?? throw new ArgumentNullException(nameof(logger));

    public async Task<PaginatedList<ReservationDto>> Handle(GetReservationsWithPaginationQuery request,
        CancellationToken cancellationToken)
    {
        _logger.LogInformation("handled");
        
        int reservationsTotalNumber = await _context.PanelReservations.CountAsync(cancellationToken);

        List<PanelReservation> reservations = await _context.PanelReservations
            .Skip((request.PageNumber - 1) * request.PageSize)
            .Take(request.PageSize)
            .Include(x => x.Account!.PanelProfile)
            .Include(x => x.Account!.PanelTelegramuser)
            .OrderByDescending(p => p.CreatedAt)
            .ToListAsync(cancellationToken);

        List<ReservationDto> mappedReservations =
            _mapper.Map<List<ReservationDto>>(reservations);


        return new PaginatedList<ReservationDto>(mappedReservations,reservationsTotalNumber,request.PageNumber,request.PageSize);
    }
}
