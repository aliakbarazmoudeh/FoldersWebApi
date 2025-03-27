using System.Text.Json.Serialization;
using AbanPay.Application.Common.DTOs.Account;
using AbanPay.Application.Common.DTOs.Base;
using AbanPay.Application.Common.DTOs.Product;

namespace AbanPay.Application.Common.DTOs.Order;

public class GetOrdersDto : OrderBaseDto 
{
    [JsonPropertyOrder(1)]
    public ProductBaseDto? Product { get; set; }

    [JsonPropertyOrder(2)]
    public AccountIncludeProfileDto? Account { get; set; }
}
