using System;
using System.Collections.Generic;

namespace AbanPay.Domain.Entities;

public partial class PanelCustomuser
{
    public string Password { get; set; } = null!;

    public DateTime? LastLogin { get; set; }

    public bool IsSuperuser { get; set; }

    public string FirstName { get; set; } = null!;

    public string LastName { get; set; } = null!;

    public string Email { get; set; } = null!;

    public bool IsStaff { get; set; }

    public bool IsActive { get; set; }

    public DateTime DateJoined { get; set; }

    public int Id { get; set; }

    public short Ban { get; set; }

    public short Rank { get; set; }

    public bool HasProfile { get; set; }

    public string Name { get; set; } = null!;

    public string? ProfilePicture { get; set; }

    public int? AccountId { get; set; }

    public int? ReferredById { get; set; }

    public DateTime CreatedAt { get; set; }

    public DateTime UpdatedAt { get; set; }

    public virtual PanelAccount? Account { get; set; }

    public virtual ICollection<PanelCustomuser> InverseReferredBy { get; set; } = new List<PanelCustomuser>();

    public virtual ICollection<PanelCustomuserGroup> PanelCustomuserGroups { get; set; } = new List<PanelCustomuserGroup>();

    public virtual ICollection<PanelCustomuserUserPermission> PanelCustomuserUserPermissions { get; set; } = new List<PanelCustomuserUserPermission>();

    public virtual PanelCustomuser? ReferredBy { get; set; }
}
