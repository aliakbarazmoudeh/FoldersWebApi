namespace AbanPay.Application.Order.Queries.GetOrdersByAccountIdWithPagination;

public class GetOrdersByAccountIdWithPaginationQueryValidator : AbstractValidator<GetOrdersByAccountIdWithPaginationQuery>
{
    public GetOrdersByAccountIdWithPaginationQueryValidator()
    {
        RuleFor(x => x.AccountId)
            .GreaterThan(0).WithMessage("Account ID must be greater than 0.");
        
        RuleFor(q=>q.PageNumber)
            .GreaterThan(0).WithMessage("PageNumber should be greater than 0");
        
        RuleFor(q => q.PageSize)
            .GreaterThan(0).WithMessage("PageSize should be greater than 0")
            .LessThanOrEqualTo(15).WithMessage("PageSize should be less than or equal to 15");
    }
}
