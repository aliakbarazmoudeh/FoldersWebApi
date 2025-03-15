using AbanPay.Application.Common.Interfaces;
using AbanPay.Application.Common.Mappings;
using AbanPay.Application.Common.Models;
using AbanPay.Domain.Entities;

namespace AbanPay.Application.Account.Queries.GetAccountsWithPagination;

public class GetAccountsWithPaginationQuery : IRequest<PaginatedList<PanelAccount>>
{
    public required int PageNumber { get; init; } = 1;
    public required int PageSize { get; init; } = 10;
}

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
