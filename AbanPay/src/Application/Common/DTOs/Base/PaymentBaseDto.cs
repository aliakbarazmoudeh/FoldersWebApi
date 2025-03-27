namespace AbanPay.Application.Common.DTOs.Base;

public class PaymentBaseDto
{
    public int Id { get; set; }
    public string? FullName { get; set; }

    public long Amount { get; set; }

    public string Method { get; set; } = null!;

    public DateTime CreatedAt { get; set; }

    public int AccountId { get; set; }

    public int? RelatedPaymentId { get; set; }

    public DateTime UpdatedAt { get; set; }

    public short Status { get; set; }
}
