namespace AbanPay.Application.Order.Queries.GetOrdersByAccountIdWithPagination;

public class GetTransactionsWithPaginationDto
{
    public int Id { get; set; }

    public decimal Amount { get; set; }

    public string Type { get; set; } = null!;

    public decimal WebFee { get; set; }

    public short Status { get; set; }

    public string Comment { get; set; } = null!;

    public short MsgId { get; set; }

    public DateTime CreatedAt { get; set; }

    public DateTime UpdatedAt { get; set; }

    public int AccountId { get; set; }

    public int ProductId { get; set; }

    public int? RelatedTransactionId { get; set; }

    public ProductDto? Product { get; set; } = null!;

}
