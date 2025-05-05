using System;
using System.Collections.Generic;

namespace AbanPay.Domain.Entities;

public partial class PanelOrder
{
    public int Id { get; set; }

    public decimal Amount { get; set; }

    public long Price { get; set; }

    public long RialRate { get; set; }

    public decimal UsdRate { get; set; }

    public decimal Fee { get; set; }

    public bool ConvertToUsd { get; set; }

    public required string Item { get; set; } 

    public Actions Action { get; set; }

    public string? Comment { get; set; }

    public short PvMsgId { get; set; }

    public OrderStatus Status { get; set; }

    public bool Lock { get; set; }

    public DateTime CreatedAt { get; set; }

    public DateTime UpdatedAt { get; set; }

    public int AccountId { get; set; }

    public int StockId { get; set; }

    public short GpMsgId { get; set; }

    public int? StockSnappshotId { get; set; }

    public int? DiscountId { get; set; }

    public virtual PanelAccount Account { get; set; } = null!;

    public virtual PanelDiscount? Discount { get; set; }

    public virtual PanelAssignedorder? PanelAssignedorder { get; set; }

    public virtual PanelReservation? PanelReservation { get; set; }

    public virtual PanelStock Stock { get; set; } = null!;

    public virtual PanelStocksnappshot? StockSnappshot { get; set; }
}
