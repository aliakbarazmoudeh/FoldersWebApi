using AbanPay.Application.Common.Interfaces;
using AbanPay.Application.Common.Mappings;
using AbanPay.Application.Common.Models;
using AbanPay.Domain.Entities;

namespace AbanPay.Application.Product.Queries.GetProductWithPagination;

public record GetProductsWithPaginationQuery : IRequest<PaginatedList<PanelProduct>>
{
    public int PageNumber { get; init; } = 1;
    public int PageSize { get; init; } = 10;
}

public class GetProductWithPaginationQueryHandler(IApplicationDbContext context)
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
