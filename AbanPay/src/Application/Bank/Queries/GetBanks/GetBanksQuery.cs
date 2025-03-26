namespace AbanPay.Application.Bank.Queries.GetBanks;

public record GetBanksQuery : IRequest<PaginatedList<PanelBank>>
{
    public int PageNumber { get; init; } = 1;
    public int PageSize { get; init; } = 10;
}
