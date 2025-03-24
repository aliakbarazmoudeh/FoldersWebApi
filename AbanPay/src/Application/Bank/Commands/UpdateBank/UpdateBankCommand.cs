namespace AbanPay.Application.Bank.Commands.UpdateBank;

public record UpdateBankCommand : IRequest<Result>
{
    public required int BankId { get; init; }
    
    public required string BankName { get; init; }

    public required string Cardnum { get; init; }

    public required string Owner { get; init; }

    public required string AccountNumber { get; init; }

    public required string Shaba { get; init; }
}
