using AbanPay.Application.Common.Interfaces;
using AbanPay.Application.Common.Mappings;
using AbanPay.Application.Common.Models;
using AbanPay.Domain.Entities;

namespace AbanPay.Application.Order.Queries.GetOrdersByAccountIdWithPagination;

public class GetOrdersByAccountIdWithPaginationQuery : IRequest<PaginatedList<PanelOrder>?>
{
    // public int? AccountId { get; init; }
    public required int PageNumber { get; init; } = 1;
    public required int PageSize { get; init; } = 15;
}

public class GetOrdersByAccountIdWithPaginationQueryHandler(IApplicationDbContext context)
    : IRequestHandler<GetOrdersByAccountIdWithPaginationQuery, PaginatedList<PanelOrder>?>
{
    private readonly IApplicationDbContext _context = context;

    public async Task<PaginatedList<PanelOrder>?> Handle(GetOrdersByAccountIdWithPaginationQuery request,
        CancellationToken cancellationToken)
    {
        return await _context.PanelOrders
            .Include(p => p.Product)
            .PaginatedListAsync(request.PageNumber, request.PageSize);
    }
}
