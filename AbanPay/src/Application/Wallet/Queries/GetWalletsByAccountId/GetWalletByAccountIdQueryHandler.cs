namespace AbanPay.Application.Wallet.Queries.GetWalletsByAccountId;

public class GetWalletByAccountIdQueryHandler(IApplicationDbContext context)
    : IRequestHandler<GetWalletsByAccountIdQuery, List<PanelWallet>>
{
    private readonly IApplicationDbContext _context = context ?? throw new ArgumentNullException(nameof(context));

    public async Task<List<PanelWallet>> Handle(GetWalletsByAccountIdQuery request, CancellationToken cancellationToken)
    {
        return await _context.PanelWallets
            .Where(wallet => wallet.AccountId == request.AccountId)
            .Include(wallet => wallet.Stock)
            .ToListAsync(cancellationToken);
    }
}
