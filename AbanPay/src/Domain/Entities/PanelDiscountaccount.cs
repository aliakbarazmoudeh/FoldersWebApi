using System;
using System.Collections.Generic;

namespace AbanPay.Domain.Entities;

public partial class PanelDiscountaccount
{
    public long Id { get; set; }

    public bool IsActive { get; set; }

    public TimeOnly ExpiredAt { get; set; }

    public int AccountId { get; set; }

    public int DiscountId { get; set; }

    public virtual PanelAccount Account { get; set; } = null!;

    public virtual PanelDiscount Discount { get; set; } = null!;
}
