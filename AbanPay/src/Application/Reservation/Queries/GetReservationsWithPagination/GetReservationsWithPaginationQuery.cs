namespace AbanPay.Application.Reservation.Queries.GetReservationsWithPagination;

public record GetReservationsWithPaginationQuery : IRequest<PaginatedList<PanelReservation>>
{
    public int PageNumber { get; init; } = 1;
    public int PageSize { get; init; } = 10;
}
