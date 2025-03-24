namespace AbanPay.Application.Bank.Queries.GetBankById;

public class GetBankByIdQueryValidator : AbstractValidator<GetBankByIdQuery>
{
    public GetBankByIdQueryValidator()
    {
        // Validation for BankID
        RuleFor(x => x.BankId)
            .GreaterThan(0).WithMessage("BankId must be greater than 0");
        
    }
}
