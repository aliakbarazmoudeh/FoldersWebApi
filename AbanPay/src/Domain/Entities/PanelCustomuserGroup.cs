using System;
using System.Collections.Generic;

namespace AbanPay.Domain.Entities;

public partial class PanelCustomuserGroup
{
    public long Id { get; set; }

    public int CustomuserId { get; set; }

    public int GroupId { get; set; }

    public virtual PanelCustomuser Customuser { get; set; } = null!;

    public virtual AuthGroup Group { get; set; } = null!;
}
