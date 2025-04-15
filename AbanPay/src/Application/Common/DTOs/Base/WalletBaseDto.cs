namespace AbanPay.Application.Common.DTOs.Base;

public class WalletBaseDto
{
    public int Id { get; set; }

    public decimal Balance { get; init; }

    public int AccountId { get; set; }

    public int StockId { get; set; }

    public required StockBaseDto Stock { get; set; }
    
    // public required AccountBaseDto Account { get; set; }
}
