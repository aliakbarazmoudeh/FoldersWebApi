namespace AbanPay.Application.Product.Queries.GetProductsWithPagination;

public class GetProductsWithPaginationQueryHandler(IApplicationDbContext context)
    : IRequestHandler<GetProductsWithPaginationQuery, PaginatedList<PanelProduct>>
{
    private readonly IApplicationDbContext _context = context;

    public async Task<PaginatedList<PanelProduct>> Handle(GetProductsWithPaginationQuery request,
        CancellationToken cancellationToken)
    {
        return await _context.PanelProducts
            .OrderByDescending(p => p.CreatedAt)
            .PaginatedListAsync(request.PageNumber, request.PageSize);
    }
}
