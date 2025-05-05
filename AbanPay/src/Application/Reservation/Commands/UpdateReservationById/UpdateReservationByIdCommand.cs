using AbanPay.Application.DTOs.Base;

namespace AbanPay.Application.Reservation.Commands.UpdateReservationById;

public class UpdateReservationByIdCommand : IRequest<Result>
{
    public required int ReservationId { get; set; }
    public required ReservationBaseDto NewReservation { get; set; }
}
