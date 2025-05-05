using System;
using System.Collections.Generic;

namespace AbanPay.Domain.Entities;

public partial class PanelTransactioncash
{
    public long Id { get; set; }

    public string? Receiver { get; set; }

    public bool AccountantApproval { get; set; }

    public int TransactionId { get; set; }

    public virtual PanelTransaction Transaction { get; set; } = null!;
}
