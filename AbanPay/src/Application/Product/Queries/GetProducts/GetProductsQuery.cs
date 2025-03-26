namespace AbanPay.Application.Product.Queries.GetProducts;

public record GetProductsQuery : IRequest<PaginatedList<PanelProduct>>
{
    public int PageNumber { get; init; } = 1;
    public int PageSize { get; init; } = 10;
}
