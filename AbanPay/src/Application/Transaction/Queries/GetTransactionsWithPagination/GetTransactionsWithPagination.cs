using AbanPay.Application.Common.Interfaces;
using AbanPay.Application.Common.Mappings;
using AbanPay.Application.Common.Models;
using AbanPay.Domain.Entities;

namespace AbanPay.Application.Transaction.Queries.GetTransactionsWithPagination;

public record GetTransactionsWithPaginationQuery : IRequest<PaginatedList<PanelTransaction>>
{
    public int PageNumber { get; init; } = 1;
    public int PageSize { get; init; } = 10;
}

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
