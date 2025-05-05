using AbanPay.Application.Profiles;

namespace AbanPay.Application.Stock.Queries.GetStocks;

public class GetStocksQueryHandler(IApplicationDbContext context)
    : IRequestHandler<GetStocksQuery, PaginatedList<PanelStock>>
{
    private readonly IApplicationDbContext _context = context ?? throw new ArgumentNullException(nameof(context));

    public async Task<PaginatedList<PanelStock>> Handle(GetStocksQuery request,
        CancellationToken cancellationToken)
    {
        return await _context.PanelStocks
            .OrderByDescending(p => p.CreatedAt)
            .PaginatedListAsync(request.PageNumber, request.PageSize);
    }
}
