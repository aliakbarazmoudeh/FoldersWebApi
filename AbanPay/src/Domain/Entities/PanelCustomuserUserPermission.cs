using System;
using System.Collections.Generic;

namespace AbanPay.Domain.Entities;

public partial class PanelCustomuserUserPermission
{
    public long Id { get; set; }

    public int CustomuserId { get; set; }

    public int PermissionId { get; set; }

    public virtual PanelCustomuser Customuser { get; set; } = null!;

    public virtual AuthPermission Permission { get; set; } = null!;
}
