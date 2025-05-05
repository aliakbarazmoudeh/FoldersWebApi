using System;
using System.Collections.Generic;

namespace AbanPay.Domain.Entities;

public partial class PanelDiscount
{
    public int Id { get; set; }

    public short Base { get; set; }

    public decimal Amount { get; set; }

    public string Code { get; set; } = null!;

    public virtual ICollection<PanelDiscountaccount> PanelDiscountaccounts { get; set; } = new List<PanelDiscountaccount>();

    public virtual ICollection<PanelOrder> PanelOrders { get; set; } = new List<PanelOrder>();
}
