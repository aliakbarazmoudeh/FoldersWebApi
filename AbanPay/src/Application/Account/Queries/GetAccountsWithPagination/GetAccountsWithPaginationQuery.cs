namespace AbanPay.Application.Account.Queries.GetAccountsWithPagination;

public class GetAccountsWithPaginationQuery : IRequest<PaginatedList<PanelAccount>>
{
    public required int PageNumber { get; init; } = 1;
    public required int PageSize { get; init; } = 10;
}
