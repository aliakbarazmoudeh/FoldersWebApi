namespace AbanPay.Application.Bank.Queries.GetBanks;

public class GetBanksQueryValidator : AbstractValidator<GetBanksQuery>
{
    public GetBanksQueryValidator()
    {
        RuleFor(q => q.PageNumber)
            .GreaterThan(0).WithMessage("PageNumber should be greater than 0");

        RuleFor(q => q.PageSize)
            .GreaterThan(0).WithMessage("PageSize should be greater than 0")
            .LessThanOrEqualTo(30).WithMessage("PageSize should be less than or equal to 15");
    }
}
