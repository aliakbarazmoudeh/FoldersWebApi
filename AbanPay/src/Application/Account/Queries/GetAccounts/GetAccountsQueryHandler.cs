namespace AbanPay.Application.Account.Queries.GetAccounts;

public class GetAccountsQueryHandler(IApplicationDbContext context)
    : IRequestHandler<GetAccountsQuery, PaginatedList<PanelAccount>>
{
    private readonly IApplicationDbContext _context = context ?? throw new ArgumentNullException(nameof(context));

    public async Task<PaginatedList<PanelAccount>> Handle(GetAccountsQuery request,
        CancellationToken cancellationToken)
    {
        int totalAccountNumber = await _context.PanelAccounts.CountAsync(cancellationToken);

        List<PanelAccount> accounts = await _context.PanelAccounts
            .OrderByDescending(x => x.CreatedAt)
            .Skip((request.PageNumber - 1) * request.PageSize)
            .Take(request.PageSize)
            .Include(account => account.PanelProfile)
            .Include(account=>account.PanelTelegramuser)
            .ToListAsync(cancellationToken);
        
        PaginatedList<PanelAccount> paginatedAccountList =
            new(accounts, totalAccountNumber, request.PageNumber, request.PageSize);

        return paginatedAccountList;
    }
}
