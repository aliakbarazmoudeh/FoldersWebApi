namespace AbanPay.Application.Reservation.Queries.GetReservations;

public record GetReservationsQuery : IRequest<PaginatedList<ReservationDto>>
{
    public int PageNumber { get; init; } = 1;
    public int PageSize { get; init; } = 10;
}
