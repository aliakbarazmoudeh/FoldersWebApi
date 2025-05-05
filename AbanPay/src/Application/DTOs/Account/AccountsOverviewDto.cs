using AbanPay.Application.DTOs.Wallet;

namespace AbanPay.Application.DTOs.Account;

public class AccountsOverviewDto 
{
    public required int Id { get; init; }
    
    public required string Name { get; init; }

    public int? Code { get; init; }
    public required List<WalletOverviewDto> Wallets { get; set; }
}
