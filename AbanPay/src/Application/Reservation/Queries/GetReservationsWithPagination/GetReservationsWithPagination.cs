using AbanPay.Application.Common.Interfaces;
using AbanPay.Application.Common.Mappings;
using AbanPay.Application.Common.Models;
using AbanPay.Domain.Entities;

namespace AbanPay.Application.Reservation.Queries.GetReservationsWithPagination;

public record GetReservationsWithPaginationQuery : IRequest<PaginatedList<PanelReservation>>
{
    public int PageNumber { get; init; } = 1;
    public int PageSize { get; init; } = 10;
}

public class GetReservationsWithPaginationQueryHandler(IApplicationDbContext context)
    : IRequestHandler<GetReservationsWithPaginationQuery, PaginatedList<PanelReservation>>
{
    private readonly IApplicationDbContext _context = context;

    public async Task<PaginatedList<PanelReservation>> Handle(GetReservationsWithPaginationQuery request,
        CancellationToken cancellationToken)
    {
        return await _context.PanelReservations
            .OrderByDescending(r => r.CreatedAt)
            .PaginatedListAsync(request.PageNumber, request.PageSize);
    }
}
