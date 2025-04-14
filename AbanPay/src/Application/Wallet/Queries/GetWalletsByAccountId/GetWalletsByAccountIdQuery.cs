namespace AbanPay.Application.Wallet.Queries.GetWalletsByAccountId;

public class GetWalletsByAccountIdQuery : IRequest<List<PanelWallet>>
{
    public required int AccountId { get; init; }
}
