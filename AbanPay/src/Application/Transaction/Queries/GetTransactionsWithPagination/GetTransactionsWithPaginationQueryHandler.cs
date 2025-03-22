namespace AbanPay.Application.Transaction.Queries.GetTransactionsWithPagination;

public class GetTransactionsWithPaginationQueryHandler(IApplicationDbContext context)
    : IRequestHandler<GetTransactionsWithPaginationQuery, PaginatedList<PanelTransaction>>
{
    private readonly IApplicationDbContext _context = context;

    public async Task<PaginatedList<PanelTransaction>> Handle(GetTransactionsWithPaginationQuery request,
        CancellationToken cancellationToken)
    {
        return await _context.PanelTransactions
            .Include(x=>x.Product)
            .OrderByDescending(x => x.CreatedAt)
            .PaginatedListAsync(request.PageNumber, request.PageSize);
    }
}
