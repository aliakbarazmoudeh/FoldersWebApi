namespace AbanPay.Application.Bank.Commands.CreateBank;

public class CreateBankCommand : IRequest<Result>
{
    public required string BankName { get; set; }

    public string Cardnum { get; set; } = null!;

    public string Owner { get; set; } = null!;

    public string AccountNumber { get; set; } = null!;

    public string Shaba { get; set; } = null!;
}
