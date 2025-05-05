using System;
using System.Collections.Generic;

namespace AbanPay.Domain.Entities;

public partial class PanelReservationsession
{
    public int Id { get; set; }

    public TimeOnly StartTime { get; set; }

    public TimeOnly EndTime { get; set; }

    public bool IsActive { get; set; }

    public DateTime CreatedAt { get; set; }

    public virtual PanelOffdate? PanelOffdate { get; set; }

    public virtual ICollection<PanelReservation> PanelReservations { get; set; } = new List<PanelReservation>();
}
