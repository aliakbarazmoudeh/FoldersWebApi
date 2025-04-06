namespace AbanPay.Application.Product.Queries.GetProducts;

public record GetStocksQuery : IRequest<PaginatedList<PanelStock>>
{
    public int PageNumber { get; init; } = 1;
    public int PageSize { get; init; } = 10;
}
