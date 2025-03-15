using AbanPay.Application.Common.Interfaces;
using AbanPay.Application.Common.Mappings;
using AbanPay.Application.Common.Models;
using AbanPay.Domain.Entities;

namespace AbanPay.Application.Payment.Queries.GetPaymentsWithPagination;

public class GetPaymentsWithPaginationQuery : IRequest<PaginatedList<PanelPayment>>
{
    public required int PageNumber { get; init; } = 1;

    public required int PageSize { get; init; } = 15;
}

public class GetPaymentsWithPaginationQueryHandler(IApplicationDbContext context)
    : IRequestHandler<GetPaymentsWithPaginationQuery, PaginatedList<PanelPayment>>
{
    private readonly IApplicationDbContext _context = context;

    public async Task<PaginatedList<PanelPayment>> Handle(GetPaymentsWithPaginationQuery request,
        CancellationToken cancellationToken)
    {
        return await _context.PanelPayments
            .OrderByDescending(x => x.CreatedAt)
            .PaginatedListAsync(request.PageNumber, request.PageSize);
    }
}
