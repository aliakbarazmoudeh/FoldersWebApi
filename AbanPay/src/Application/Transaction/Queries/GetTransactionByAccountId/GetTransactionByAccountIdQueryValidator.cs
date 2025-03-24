namespace AbanPay.Application.Transaction.Queries.GetTransactionByAccountId;

public class GetTransactionByAccountIdQueryValidator : AbstractValidator<GetTransactionByAccountIdQuery>
{
    public GetTransactionByAccountIdQueryValidator()
    {
        RuleFor(x=>x.AccountId)
            .GreaterThan(0).WithMessage("Account ID must be greater than 0");
    }
}
