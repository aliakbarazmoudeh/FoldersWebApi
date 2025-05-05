using System.Text.Json.Serialization;
using AbanPay.Application.DTOs.Account;
using AbanPay.Application.DTOs.Base;

namespace AbanPay.Application.DTOs.Order;

public class GetOrdersDto : OrderBaseDto 
{
    [JsonPropertyOrder(1)]
    public StockBaseDto? Stock { get; set; }

    [JsonPropertyOrder(2)]
    public AccountIncludeProfileDto? Account { get; set; }
}
