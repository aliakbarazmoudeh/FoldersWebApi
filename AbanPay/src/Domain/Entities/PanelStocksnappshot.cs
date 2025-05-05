using System;
using System.Collections.Generic;

namespace AbanPay.Domain.Entities;

public partial class PanelStocksnappshot
{
    public int Id { get; set; }

    public decimal UsdRate { get; set; }

    public long RialRate { get; set; }

    public bool ConvertToUsd { get; set; }

    public DateTime CreatedAt { get; set; }

    public int StockId { get; set; }

    public virtual PanelOrder? PanelOrder { get; set; }

    public virtual PanelTransaction? PanelTransaction { get; set; }

    public virtual PanelStock Stock { get; set; } = null!;
}
