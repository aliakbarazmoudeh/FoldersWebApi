namespace AbanPay.Application.Reservation.Commands.DeleteReservationById;

public class DeleteReservationByIdCommand : IRequest<Result>
{
    public required int ReservationId { get; init; }
}
