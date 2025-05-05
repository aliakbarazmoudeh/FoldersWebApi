using System;
using System.Collections.Generic;

namespace AbanPay.Domain.Entities;

public partial class PanelOfflist
{
    public int Id { get; set; }

    public short OffType { get; set; }

    public string Code { get; set; } = null!;

    public bool IsActive { get; set; }

    public TimeOnly ExpiredAt { get; set; }

    public int AccountId { get; set; }

    public virtual PanelAccount Account { get; set; } = null!;
}
