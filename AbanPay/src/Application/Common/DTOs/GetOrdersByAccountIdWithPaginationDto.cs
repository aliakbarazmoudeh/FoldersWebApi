namespace AbanPay.Application.Order.Queries.GetOrdersByAccountIdWithPagination;

public class GetOrdersByAccountIdWithPaginationDto
{
    public int Id { get; set; }
    public string? FullName { get; set; }

    public decimal Amount { get; set; }

    public long Price { get; set; }

    public long RialRate { get; set; }

    public decimal UsdRate { get; set; }

    public decimal Fee { get; set; }

    public bool ConvertToUsd { get; set; }

    public string? Item { get; set; }

    public bool Type { get; set; }

    public string? Comment { get; set; }

    public short MsgId { get; set; }

    public short Status { get; set; }

    public bool Lock { get; set; }

    public DateTime CreatedAt { get; set; }

    public DateTime UpdatedAt { get; set; }

    public int ProductId { get; set; }

    public ProductDto? Product { get; set; }
    public AccountDto? Account { get; set; }
}
