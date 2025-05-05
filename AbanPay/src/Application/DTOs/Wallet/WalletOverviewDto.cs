using AbanPay.Application.DTOs.Stock;

namespace AbanPay.Application.DTOs.Wallet;

public class WalletOverviewDto  
{
    public int Id { get; set; }
    public decimal Balance { get; set; }
    public required StockOverviewDto  Stock{ get; set; }
}
