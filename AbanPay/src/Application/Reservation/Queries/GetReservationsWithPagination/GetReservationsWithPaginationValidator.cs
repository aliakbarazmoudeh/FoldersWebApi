namespace AbanPay.Application.Reservation.Queries.GetReservationsWithPagination;

public class GetReservationsWithPaginationValidator :AbstractValidator<GetReservationsWithPaginationQuery>
{
    public GetReservationsWithPaginationValidator()
    {
        
        RuleFor(q=>q.PageNumber)
            .GreaterThan(0).WithMessage("PageNumber should be greater than 0");
        
        RuleFor(q => q.PageSize)
            .GreaterThan(0).WithMessage("PageSize should be greater than 0")
            .LessThanOrEqualTo(15).WithMessage("PageSize should be less than or equal to 15");

        
    }
}
