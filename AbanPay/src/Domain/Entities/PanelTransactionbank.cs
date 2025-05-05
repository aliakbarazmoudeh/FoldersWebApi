using System;
using System.Collections.Generic;

namespace AbanPay.Domain.Entities;

public partial class PanelTransactionbank
{
    public long Id { get; set; }

    public int BankId { get; set; }

    public int TransactionId { get; set; }

    public virtual PanelBank Bank { get; set; } = null!;

    public virtual PanelTransaction Transaction { get; set; } = null!;
}
