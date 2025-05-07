using AbanPay.Domain.Enums;

namespace AbanPay.Application.DTOs.Base;

public class PaymentBaseDto
{
    public int Id { get; set; }
    
    public required string FullName { get; set; }

    public long Amount { get; set; }

    private PaymentMethods _methods { get; set; }

    public required string Method
    {
        get => _methods.ToString();
        set => _methods = value switch
        {
            "B" => PaymentMethods.Bank,
            "C" => PaymentMethods.Cash,
            "D" => PaymentMethods.Deposite,
            "G" => PaymentMethods.Gateway,
            "T" => PaymentMethods.Transfer,
            _ => default
        };
    }

    public DateTime CreatedAt { get; set; }

    public int AccountId { get; set; }

    public int? RelatedPaymentId { get; set; }

    public DateTime UpdatedAt { get; set; }

    private PaymentStatus _status { get; set; }

    public required string Status
    {
        get => _status.ToString();
        set => _status = value switch
        {
            "0" => PaymentStatus.Pending,
            "1" => PaymentStatus.Failed,
            "2" => PaymentStatus.Completed,
            "3" => PaymentStatus.Cancel,
            _ => default
        };
        
    }
    
}
