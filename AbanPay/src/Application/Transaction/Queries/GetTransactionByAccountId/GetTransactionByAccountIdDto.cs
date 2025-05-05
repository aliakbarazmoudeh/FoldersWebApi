using System.Text.Json.Serialization;
using AbanPay.Application.DTOs.Base;

namespace AbanPay.Application.Transaction.Queries.GetTransactionByAccountId;

public class GetTransactionByAccountIdDto : TransactionBaseDto
{
    [JsonPropertyOrder(1)]
    public AccountBaseDto? Account { get; init; }
    
    [JsonPropertyOrder(2)] 
    public StockBaseDto? Stock { get; init; }
    
    
}
