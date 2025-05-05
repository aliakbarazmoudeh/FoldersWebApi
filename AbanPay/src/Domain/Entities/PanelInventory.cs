using System;
using System.Collections.Generic;

namespace AbanPay.Domain.Entities;

public partial class PanelInventory
{
    public int Id { get; set; }

    public short Code { get; set; }

    public DateTime CreatedAt { get; set; }

    public DateTime UpdatedAt { get; set; }

    public int? AccountId { get; set; }

    public virtual PanelAccount? Account { get; set; }
}
