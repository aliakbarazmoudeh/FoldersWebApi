namespace AbanPay.Application.Reservation.Queries.GetReservationById;

public record GetReservationByIdQuery : IRequest<Result<PanelReservation?>>
{
    public required int ReservationId { get; set; }
}
