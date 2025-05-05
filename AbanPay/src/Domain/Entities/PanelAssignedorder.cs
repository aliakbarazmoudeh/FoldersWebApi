using System;
using System.Collections.Generic;

namespace AbanPay.Domain.Entities;

public partial class PanelAssignedorder
{
    public int Id { get; set; }

    public decimal Fee { get; set; }

    public long Price { get; set; }

    public DateTime CreatedAt { get; set; }

    public DateTime UpdatedAt { get; set; }

    public int AccountId { get; set; }

    public int OrderId { get; set; }

    public long RialRate { get; set; }

    public decimal UsdRate { get; set; }

    public virtual PanelAccount Account { get; set; } = null!;

    public virtual PanelOrder Order { get; set; } = null!;
}
