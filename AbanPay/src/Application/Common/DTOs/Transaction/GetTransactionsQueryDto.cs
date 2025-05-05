using System.Text.Json.Serialization;
using AbanPay.Application.Common.DTOs.Base;

namespace AbanPay.Application.Common.DTOs.Transaction;

public class GetTransactionsQueryDto : TransactionBaseDto
{
    [JsonPropertyOrder(1)]
    public AccountBaseDto? Account { get; set; }
    [JsonPropertyOrder(2)]
    public StockBaseDto? Stock { get; set; }
}
