namespace AbanPay.Domain.Entities;

public partial class PanelReservation
{
    private PanelReservation() { } // For EF Core

    private PanelReservation(DateOnly date, int orderId, int accountId)
    {
        Date = date;
        Status = (int)ReservationStatus.Pending;
        AccountId = accountId;
        CreatedAt = DateTime.UtcNow;
        OrderId = orderId;
    }

    public ValidationResult<PanelReservation> IsValidReservation()
    {
        List<string> failures = new List<string>();
        
        if (Date is null) 
            failures.Add("Date is required.");
        
        if (OrderId is null)
            failures.Add("OrderId is required.");

        return failures.Count() is not 0 ? ValidationResult<PanelReservation>.Failure(failures) : ValidationResult<PanelReservation>.Success(this);
    }

    public PanelReservation CreateNewReservation()
    {
        CreatedAt = DateTime.UtcNow;
        Status = (int)ReservationStatus.Pending;
        
        return this;
    }
    
    public void SetOrderId(int orderId) => OrderId = orderId;
}
