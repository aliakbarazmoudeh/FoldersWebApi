namespace AbanPay.Domain.Entities;

public partial class PanelOrder
{
    public void SetStockInformation(int amount, int fee, PanelStock stock)
    {
        Amount = amount;
        Fee = fee;
        RialRate = stock.RialRate;
        ConvertToUsd = stock.ConvertToUsd;
        UsdRate = stock.UsdRate;
        Price = (long)(Amount + Fee) * stock.RialRate;
        StockId = stock.Id;        
    }

    public void ApplyDiscount(PanelDiscount discount) { }

    public static PanelOrder CreateNewReservationOrder(int accountId)
    {
        return new PanelOrder
        {
            Action = Actions.Buy,
            Item = "S",
            Status = (int)OrderStatus.Pending,
            Lock = true,
            CreatedAt = DateTime.Now,
            AccountId = accountId,
        };
    }

}
