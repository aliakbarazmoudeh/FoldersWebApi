namespace AbanPay.Application.DTOs.Base;

public class TransactionHeaderBaseDto
{
    public int Id { get; set; }

    public short Title { get; set; }

    public short Status { get; set; }

    public string Comment { get; set; } = null!;

    public int PayeeTransactionId { get; set; }

    public int PayerTransactionId { get; set; }
}
