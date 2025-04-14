namespace AbanPay.Application.Wallet.Queries.GetWallets;

public class GetWalletsQuery : IRequest<PaginatedList<PanelWallet>>
{
    public required int PageNumber { get; init; } = 1;
    public required int PageSize { get; init; } = 15;
}
