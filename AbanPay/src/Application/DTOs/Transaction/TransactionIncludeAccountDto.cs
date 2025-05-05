using System.Text.Json.Serialization;
using AbanPay.Application.DTOs.Base;

namespace AbanPay.Application.DTOs.Transaction;

public class TransactionIncludeAccountDto : TransactionBaseDto
{
    [JsonPropertyOrder(1)] 
    public required AccountBaseDto Account { get; init; }
}
