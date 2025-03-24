namespace AbanPay.Application.Reservation.Queries.GetReservationsByAccountId;

public class GetReservationsByAccountIdQuery : IRequest<PaginatedList<PanelReservation>>
{
    public required int AccountId { get; init; }
    public required int PageNumber { get; init; }
    public required int PageSize { get; init; }
}
