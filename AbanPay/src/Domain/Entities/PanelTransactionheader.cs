using System;
using System.Collections.Generic;

namespace AbanPay.Domain.Entities;

public partial class PanelTransactionheader
{
    public int Id { get; set; }

    public short Title { get; set; }

    public short Status { get; set; }

    public string Comment { get; set; } = null!;

    public int PayeeTransactionId { get; set; }

    public int PayerTransactionId { get; set; }

    public virtual PanelTransaction PayeeTransaction { get; set; } = null!;

    public virtual PanelTransaction PayerTransaction { get; set; } = null!;
}
