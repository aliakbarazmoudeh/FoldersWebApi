using System.Text.Json.Serialization;
using AbanPay.Application.Common.DTOs.Base;

namespace AbanPay.Application.Transaction.Queries.GetTransactionByAccountId;

public class GetTransactionByAccountIdDto : TransactionBaseDto
{
    [JsonPropertyOrder(1)]
    public AccountBaseDto? Account { get; init; }
    
    [JsonPropertyOrder(2)] 
    public StockBaseDto? Stock { get; init; }
    
    
}
