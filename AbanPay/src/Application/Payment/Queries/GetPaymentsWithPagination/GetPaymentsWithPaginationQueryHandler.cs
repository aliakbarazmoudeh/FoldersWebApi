namespace AbanPay.Application.Payment.Queries.GetPaymentsWithPagination;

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
