namespace AbanPay.Application.Account.Queries.GetAccountById;

public class GetAccountByIdQueryValidator : AbstractValidator<GetAccountByIdQuery>
{
    public GetAccountByIdQueryValidator()
    {
        RuleFor(q => q.AccountId)
            .GreaterThan(0).WithMessage("AccountId should be greater than 0");
    }
}
