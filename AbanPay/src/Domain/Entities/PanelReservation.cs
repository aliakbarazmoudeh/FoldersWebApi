using System;
using System.Collections.Generic;

namespace AbanPay.Domain.Entities;

public partial class PanelReservation
{
    public int Id { get; set; }

    public DateOnly? Date { get; set; }

    public short Status { get; set; }

    public DateTime CreatedAt { get; set; }

    public int AccountId { get; set; }

    public int? OrderId { get; set; }

    public int SessionId { get; set; }

    public virtual PanelAccount Account { get; set; } = null!;

    public virtual PanelOrder? Order { get; set; }

    public virtual PanelReservationsession Session { get; set; } = null!;
}
