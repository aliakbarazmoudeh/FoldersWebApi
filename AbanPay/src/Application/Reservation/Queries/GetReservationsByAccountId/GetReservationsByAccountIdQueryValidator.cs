namespace AbanPay.Application.Reservation.Queries.GetReservationsByAccountId;

public class GetReservationsByAccountIdQueryValidator : AbstractValidator<GetReservationsByAccountIdQuery>
{
    public GetReservationsByAccountIdQueryValidator()
    {
        RuleFor(x=>x.AccountId)
            .GreaterThan(0).WithMessage("Account Id must be greater than 0");

        RuleFor(q=>q.PageNumber)
            .GreaterThan(0).WithMessage("PageNumber should be greater than 0");
        
        RuleFor(q => q.PageSize)
            .GreaterThan(0).WithMessage("PageSize should be greater than 0")
            .LessThanOrEqualTo(30).WithMessage("PageSize should be less than or equal to 15");

    }
}
