namespace AbanPay.Application.Transaction.Queries.GetTransactionByAccountId;

public class GetTransactionByAccountIdQueryHandler(IApplicationDbContext context)
    : IRequestHandler<GetTransactionByAccountIdQuery, PaginatedList<PanelTransaction>>
{
    private readonly IApplicationDbContext _context = context ?? throw new ArgumentNullException(nameof(context));

    public async Task<PaginatedList<PanelTransaction>> Handle(GetTransactionByAccountIdQuery request,
        CancellationToken cancellationToken)
    {
        return await _context.PanelTransactions
            .Where(p => p.AccountId == request.AccountId)
            .PaginatedListAsync(request.PageNumber, request.PageSize);
    }
}
