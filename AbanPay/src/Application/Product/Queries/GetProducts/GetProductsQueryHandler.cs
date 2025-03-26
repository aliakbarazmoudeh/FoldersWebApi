namespace AbanPay.Application.Product.Queries.GetProducts;

public class GetProductsQueryHandler(IApplicationDbContext context)
    : IRequestHandler<GetProductsQuery, PaginatedList<PanelProduct>>
{
    private readonly IApplicationDbContext _context = context;

    public async Task<PaginatedList<PanelProduct>> Handle(GetProductsQuery request,
        CancellationToken cancellationToken)
    {
        return await _context.PanelProducts
            .OrderByDescending(p => p.CreatedAt)
            .PaginatedListAsync(request.PageNumber, request.PageSize);
    }
}
