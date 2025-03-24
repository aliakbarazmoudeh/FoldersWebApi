namespace AbanPay.Application.Order.Queries.GetOrdersByAccountIdWithPagination;

public class GetOrdersByAccountIdWithPaginationQueryValidator : AbstractValidator<GetOrdersByAccountIdWithPaginationQuery>
{
    public GetOrdersByAccountIdWithPaginationQueryValidator()
    {
        RuleFor(x => x.AccountId)
            .GreaterThan(0).WithMessage("Account ID must be greater than 0.");
    }
}
