using System;
using System.Collections.Generic;

namespace AbanPay.Domain.Entities;

public partial class PanelTransaction
{
    public int Id { get; set; }

    public decimal Amount { get; set; }

    public decimal WebFee { get; set; }

    public short Status { get; set; }

    public string Comment { get; set; } = null!;

    public short PvMsgId { get; set; }

    public DateTime CreatedAt { get; set; }

    public DateTime UpdatedAt { get; set; }

    public int AccountId { get; set; }

    public int StockId { get; set; }

    public int? RelatedTransactionId { get; set; }

    public short GpMsgId { get; set; }

    public bool? Flow { get; set; }

    public int? StockSnappshotId { get; set; }

    public virtual PanelAccount Account { get; set; } = null!;

    public virtual PanelTransaction? InverseRelatedTransaction { get; set; }

    public virtual PanelSurvey? PanelSurvey { get; set; }

    public virtual PanelTransactionbank? PanelTransactionbank { get; set; }

    public virtual PanelTransactioncash? PanelTransactioncash { get; set; }

    public virtual PanelTransactiongateway? PanelTransactiongateway { get; set; }

    public virtual PanelTransactionheader? PanelTransactionheaderPayeeTransaction { get; set; }

    public virtual PanelTransactionheader? PanelTransactionheaderPayerTransaction { get; set; }

    public virtual PanelTransaction? RelatedTransaction { get; set; }

    public virtual PanelStock Stock { get; set; } = null!;

    public virtual PanelStocksnappshot? StockSnappshot { get; set; }
}
