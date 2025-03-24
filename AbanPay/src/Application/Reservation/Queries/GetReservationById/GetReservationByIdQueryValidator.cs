namespace AbanPay.Application.Reservation.Queries.GetReservationById;

public class GetReservationByIdQueryValidator : AbstractValidator<GetReservationByIdQuery>
{
    public GetReservationByIdQueryValidator()
    {
        RuleFor(x => x.ReservationId)
            .GreaterThan(0).WithMessage("Reservation ID must be greater than 0.");
        
    }
}
