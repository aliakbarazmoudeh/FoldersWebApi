namespace AbanPay.Application.Reservation.Commands.CreateReservation;

public class CreateReservationValidator : AbstractValidator<CreateReservationCommand>
{
    public CreateReservationValidator()
    {
        RuleFor(reservation => reservation.Date)
            .NotNull().WithMessage("Date is required.");
        
        RuleFor(reservation => reservation.AccountId)
            .NotNull().WithMessage("Account Id is required.")
            .GreaterThan(0).WithMessage("Account Id is invalid");
        
    }
}
