namespace AbanPay.Application.Account.Queries.GetAccounts;

public class GetAccountsQueryHandler(IApplicationDbContext context)
    : IRequestHandler<GetAccountsQuery, PaginatedList<PanelAccount>>
{
    private readonly IApplicationDbContext _context = context;

    public async Task<PaginatedList<PanelAccount>> Handle(GetAccountsQuery request,
        CancellationToken cancellationToken)
    {
        int totalAccountNumber = await _context.PanelAccounts.CountAsync(cancellationToken);

        List<PanelAccount> accounts = await _context.PanelAccounts
            .Skip((request.PageNumber - 1) * request.PageSize)
            .Take(request.PageSize)
            .OrderByDescending(x => x.CreatedAt)
            .Include(x => x.PanelTelegramuser)
            .Include(x => x.PanelProfile)
            .ToListAsync(cancellationToken);

        PaginatedList<PanelAccount> paginatedAccountList =
            new PaginatedList<PanelAccount>(accounts, totalAccountNumber, request.PageNumber, request.PageSize);

        return paginatedAccountList;
    }
}
