namespace AbanPay.Application.Account.Queries.GetAccountsWithPagination;

public class GetAccountsWithPaginationQueryHandler(IApplicationDbContext context)
    : IRequestHandler<GetAccountsWithPaginationQuery, PaginatedList<PanelAccount>>
{
    private readonly IApplicationDbContext _context = context;

    public async Task<PaginatedList<PanelAccount>> Handle(GetAccountsWithPaginationQuery request,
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
