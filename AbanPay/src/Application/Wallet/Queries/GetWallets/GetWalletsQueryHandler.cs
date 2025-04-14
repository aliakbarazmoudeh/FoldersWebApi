namespace AbanPay.Application.Wallet.Queries.GetWallets;


public class GetWalletsQueryHandler(IApplicationDbContext context) : IRequestHandler<GetWalletsQuery, PaginatedList<PanelWallet>>
{
    private readonly IApplicationDbContext _context = context ?? throw new ArgumentNullException(nameof(context));

    public async Task<PaginatedList<PanelWallet>> Handle(GetWalletsQuery request, CancellationToken cancellationToken)
    {
        int walletCounts = await _context.PanelWallets.CountAsync(cancellationToken);
        
        List<PanelWallet> wallets = await context.PanelWallets
            .OrderByDescending(wallet => wallet.CreatedAt)
            .Skip((request.PageNumber - 1) * request.PageSize)
            .Take(request.PageSize)
            .Include(x => x.Account)
            .Include(x => x.Stock)
            .ToListAsync(cancellationToken);

        PaginatedList<PanelWallet> paginatedWallets = new PaginatedList<PanelWallet>(wallets, walletCounts,
            request.PageNumber, request.PageSize);
        
        return paginatedWallets;
    }
}


