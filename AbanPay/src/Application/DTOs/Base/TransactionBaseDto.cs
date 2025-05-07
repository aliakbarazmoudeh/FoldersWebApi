using AbanPay.Domain.Enums;

namespace AbanPay.Application.DTOs.Base;

public class TransactionBaseDto
{
    public int Id { get; set; }
    public required string FullName { get; set; }

    public decimal Amount { get; set; }

    public decimal WebFee { get; set; }

    private TransactionStatus _status { get; set; }

    public required string Status
    {
        get => _status.ToString();
        set => _status = value switch
        {
            "0" => TransactionStatus.Pending,
            "1" => TransactionStatus.Failed,
            "2" => TransactionStatus.Completed,
            "3" => TransactionStatus.Cancel,
            _ => default
        };
        
    }
    
    private Flows _flow { get; set; }

    public required string Flow
    {
        get => _flow.ToString();
        set => _flow = value switch
        {
            "True" => Flows.Outbound,
            "False" => Flows.Inbound,
            _ => default
        };
        
    }

    public string Comment { get; set; } = null!;

    public short MsgId { get; set; }

    public DateTime CreatedAt { get; set; }

    public DateTime UpdatedAt { get; set; }

    public int AccountId { get; set; }

    public int StockId { get; set; }

    public int? RelatedTransactionId { get; set; }
}
