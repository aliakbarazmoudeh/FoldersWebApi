using System.Text.Json.Serialization;
using AbanPay.Application.DTOs.Base;
using AbanPay.Application.DTOs.Stock;

namespace AbanPay.Application.DTOs.Transaction;

public class GetTransactionsQueryDto : TransactionBaseDto
{
    [JsonPropertyOrder(1)]
    public StockOverviewDto? Stock { get; set; }
}
