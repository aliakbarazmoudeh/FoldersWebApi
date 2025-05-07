using System;
using System.Collections.Generic;

namespace AbanPay.Domain.Entities;

public partial class PanelOffdate
{
    public int Id { get; set; }

    public DateOnly Date { get; set; }

    public int? SessionId { get; set; }

    public virtual PanelReservationsession Session { get; set; } = null!;
}
