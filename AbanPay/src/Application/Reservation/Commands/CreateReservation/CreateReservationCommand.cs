namespace AbanPay.Application.Reservation.Commands.CreateReservation;

public class CreateReservationCommand : IRequest<Result>
{
    public DateOnly Date { get; init; }
    public required int SessionId { get; init; }
    public required int AccountId { get; init; }
}
