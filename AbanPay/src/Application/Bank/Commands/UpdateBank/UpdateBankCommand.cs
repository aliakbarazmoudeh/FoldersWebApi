namespace AbanPay.Application.Bank.Commands.UpdateBank;

public record UpdateBankCommand : IRequest<Result>
{
    public required int BankId { get; init; }
    
    public string? BankName { get; init; }

    public string? Cardnum { get; init; }

    public string? Owner { get; init; }

    public string? AccountNumber { get; init; }

    public string? Shaba { get; init; }
}
