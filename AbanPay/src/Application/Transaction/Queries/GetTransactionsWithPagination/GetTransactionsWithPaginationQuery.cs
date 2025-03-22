namespace AbanPay.Application.Transaction.Queries.GetTransactionsWithPagination;

public record GetTransactionsWithPaginationQuery : IRequest<PaginatedList<PanelTransaction>>
{
    public int PageNumber { get; init; } = 1;
    public int PageSize { get; init; } = 10;
}
