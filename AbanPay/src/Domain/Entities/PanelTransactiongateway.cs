using System;
using System.Collections.Generic;

namespace AbanPay.Domain.Entities;

public partial class PanelTransactiongateway
{
    public long Id { get; set; }

    public string TransactionDetails { get; set; } = null!;

    public bool GatewayConfirmation { get; set; }

    public int TransactionId { get; set; }

    public virtual PanelTransaction Transaction { get; set; } = null!;
}
