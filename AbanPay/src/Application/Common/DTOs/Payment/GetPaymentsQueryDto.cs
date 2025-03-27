using System.Text.Json.Serialization;
using AbanPay.Application.Common.DTOs.Account;
using AbanPay.Application.Common.DTOs.Base;

namespace AbanPay.Application.Common.DTOs.Payment;

public class GetPaymentsQueryDto : PaymentBaseDto
{
    [JsonPropertyOrder(1)]
    public AccountIncludeProfileDto? Account { get; set; }
}
