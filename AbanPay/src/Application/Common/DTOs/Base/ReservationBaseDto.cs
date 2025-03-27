namespace AbanPay.Application.Common.DTOs.Base;

public class ReservationBaseDto
{
    public int Id { get; set; }

    public int AccountId { get; set; }
    public string? FullName { get; set; }

    public DateOnly? Date { get; set; }

    public TimeOnly? Time { get; set; }

    public int? Duration { get; set; }

    public string Status { get; set; } = null!;
    
    public DateTime? ApprovedAt { get; set; }

    public DateTime CreatedAt { get; set; }
}
