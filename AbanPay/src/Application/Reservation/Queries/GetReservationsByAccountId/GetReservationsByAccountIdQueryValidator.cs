namespace AbanPay.Application.Reservation.Queries.GetReservationsByAccountId;

public class GetReservationsByAccountIdQueryValidator : AbstractValidator<GetReservationsByAccountIdQuery>
{
    public GetReservationsByAccountIdQueryValidator()
    {
        RuleFor(x=>x.AccountId)
            .GreaterThan(0).WithMessage("Account Id must be greater than 0");
        
    }
}
