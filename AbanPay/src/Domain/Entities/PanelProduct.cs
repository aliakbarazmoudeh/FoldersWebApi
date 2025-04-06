using System;
using System.Collections.Generic;

namespace AbanPay.Domain.Entities;

public partial class PanelProduct
{
    public int Id { get; set; }

    public string Iso { get; set; } = null!;

    public string Name { get; set; } = null!;

    public bool Type { get; set; }

    public bool ConvertToUsd { get; set; }

    public decimal UsdRate { get; set; }

    public long RialRate { get; set; }

    public long Limit { get; set; }

    public int SortOrder { get; set; }

    public DateTime CreatedAt { get; set; }

    public DateTime UpdatedAt { get; set; }
}
