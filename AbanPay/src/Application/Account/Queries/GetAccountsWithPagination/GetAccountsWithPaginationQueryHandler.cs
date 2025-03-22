namespace AbanPay.Application.Account.Queries.GetAccountsWithPagination;

public class GetAccountsWithPaginationQueryHandler(IApplicationDbContext context)
    : IRequestHandler<GetAccountsWithPaginationQuery, PaginatedList<PanelAccount>>
{
    private readonly IApplicationDbContext _context = context;

    public async Task<PaginatedList<PanelAccount>> Handle(GetAccountsWithPaginationQuery request,
        CancellationToken cancellationToken)
    {
        return await _context.PanelAccounts
            .OrderByDescending(x => x.CreatedAt)
            .Include(x => x.PanelTelegramuser)
            .Include(x => x.PanelProfile)
            .PaginatedListAsync(request.PageNumber, request.PageSize);
    }
}
