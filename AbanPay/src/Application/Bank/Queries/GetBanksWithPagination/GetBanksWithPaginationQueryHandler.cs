namespace AbanPay.Application.Bank.Queries.GetBanksWithPagination;

public class GetBanksWithPaginationQueryHandler(IApplicationDbContext context)
    : IRequestHandler<GetBanksWithPaginationQuery, PaginatedList<PanelBank>>
{
    private readonly IApplicationDbContext _context = context;

    public async Task<PaginatedList<PanelBank>> Handle(GetBanksWithPaginationQuery request,
        CancellationToken cancellationToken)
    {
        return await _context.PanelBanks
            .OrderByDescending(b => b.Id)
            .PaginatedListAsync(request.PageNumber, request.PageSize);
    }
}
