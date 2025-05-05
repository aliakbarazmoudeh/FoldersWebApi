using System.Text.Json.Serialization;
using AbanPay.Application.DTOs.Account;
using AbanPay.Application.DTOs.Base;

namespace AbanPay.Application.DTOs.Payment;

public class GetPaymentsQueryDto : PaymentBaseDto
{
    [JsonPropertyOrder(1)]
    public AccountIncludeProfileDto? Account { get; set; }
}
