using System.Text.Json.Serialization;
using AbanPay.Application.Common.DTOs.Account;
using AbanPay.Application.Common.DTOs.Base;

namespace AbanPay.Application.Common.DTOs.Order;

public class GetOrdersDto : OrderBaseDto 
{
    [JsonPropertyOrder(1)]
    public AccountBaseDto? Account { get; set; }
    
    [JsonPropertyOrder(2)]
    public StockBaseDto? Stock { get; set; }
    
    [JsonPropertyOrder(3)]
    public PanelStocksnappshot? StockSnappshot { get; set; }

}
