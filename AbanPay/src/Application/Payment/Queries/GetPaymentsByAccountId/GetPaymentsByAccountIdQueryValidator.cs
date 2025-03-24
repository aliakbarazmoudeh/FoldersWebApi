namespace AbanPay.Application.Payment.Queries.GetPaymentsByAccountId;

public class GetPaymentsByAccountIdQueryValidator : AbstractValidator<GetPaymentsByAccountIdQuery>
{
    public GetPaymentsByAccountIdQueryValidator()
    {
        RuleFor(q => q.AccountId)
            .GreaterThan(0).WithMessage("Account ID must be greater than 0");
    }
}
