namespace AbanPay.Application.Product.Queries.GetProductWithPagination;

public record GetProductsWithPaginationQuery : IRequest<PaginatedList<PanelProduct>>
{
    public int PageNumber { get; init; } = 1;
    public int PageSize { get; init; } = 10;
}
