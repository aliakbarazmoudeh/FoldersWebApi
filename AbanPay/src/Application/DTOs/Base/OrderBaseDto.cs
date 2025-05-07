using AbanPay.Domain.Enums;

namespace AbanPay.Application.DTOs.Base;

public class OrderBaseDto
{
    public int Id { get; set; }
    public required string FullName { get; set; }
    
    public decimal Amount { get; set; }

    public long Price { get; set; } 

    public long RialRate { get; set; }

    public decimal UsdRate { get; set; } 

    public decimal Fee { get; set; } 

    public bool ConvertToUsd { get; set; }

    private ItemType _item;
    public string Item
    {
        get => _item.ToString();
        set
        {
            _item = value switch
            {
                "S" => ItemType.Service,
                "I" => ItemType.Item,
                "P" => ItemType.Stock,
                _ => default // Fallback for unmatched cases
            };
        }
    }


    private Actions _actions { get; set; }

    public required string Action
    {
        get => _actions.ToString();
        set => _actions = value switch
        {
            "False" => Actions.Sell,
            "True" => Actions.Buy,
            _ => default
        };
    }  
    // public 
    
    public string? Comment { get; set; } 

    public short PvMsgId { get; set; }

    private OrderStatus _status { get;  set; }

    public required string Status
    {
        get => _status.ToString();
        set
        {
            _status = value switch
            {
                "0" => OrderStatus.Pending,
                "1" => OrderStatus.Failed,
                "2" => OrderStatus.Completed,
                "3" => OrderStatus.Cancel,
                _ => default
            };
        }
    }

    public bool Lock { get; set; }

    public DateTime CreatedAt { get; set; }

    public DateTime UpdatedAt { get; set; }

    public int StockId { get; set; }
}
