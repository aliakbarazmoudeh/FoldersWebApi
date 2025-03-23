namespace AbanPay.Application.Bank.Queries.GetBanksWithPagination;

public record GetBanksWithPaginationQuery : IRequest<PaginatedList<PanelBank>>
{
    public int PageNumber { get; init; } = 1;
    public int PageSize { get; init; } = 10;
}
