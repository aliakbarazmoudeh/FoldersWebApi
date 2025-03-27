namespace AbanPay.Application.Common.DTOs.Bank;

public class UpdateBankCommandDto
{
    public string? BankName { get; init; }

    public string? Cardnum { get; init; } 

    public string? Owner { get; init; } 

    public string? AccountNumber { get; init; } 

    public string? Shaba { get; init; } 
}
