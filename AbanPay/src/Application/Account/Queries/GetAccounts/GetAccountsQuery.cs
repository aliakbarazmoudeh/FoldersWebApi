namespace AbanPay.Application.Account.Queries.GetAccounts;

public class GetAccountsQuery : IRequest<PaginatedList<PanelAccount>>
{
    public required int PageNumber { get; init; } = 1;
    public required int PageSize { get; init; } = 10;
}
