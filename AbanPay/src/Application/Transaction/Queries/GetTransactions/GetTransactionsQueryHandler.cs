using AbanPay.Application.Common.DTOs.Transaction;

namespace AbanPay.Application.Transaction.Queries.GetTransactions;

public class GetTransactionsQueryHandler(IApplicationDbContext context, IMapper mapper)
    : IRequestHandler<GetTransactionsQuery, PaginatedList<GetTransactionsQueryDto>>
{
    private readonly IApplicationDbContext _context = context ?? throw new ArgumentNullException(nameof(context));
    private readonly IMapper _mapper = mapper ?? throw new ArgumentNullException(nameof(mapper));

    public async Task<PaginatedList<GetTransactionsQueryDto>> Handle(GetTransactionsQuery request,
        CancellationToken cancellationToken)
    {
        int transactionTotalNumber = await _context.PanelTransactions.CountAsync(cancellationToken);

        List<PanelTransaction> transactions = await _context.PanelTransactions
            .Skip((request.PageNumber - 1) * request.PageSize)
            .Take(request.PageSize)
            .Include(x => x.Stock)
            .Include(x => x.Account)
            .Include(transaction => transaction.RelatedTransaction)
            .OrderByDescending(p => p.CreatedAt)
            .ToListAsync(cancellationToken);

        List<GetTransactionsQueryDto> mappedTransactions =
            _mapper.Map<List<GetTransactionsQueryDto>>(transactions);
        

        return new PaginatedList<GetTransactionsQueryDto>(mappedTransactions, transactionTotalNumber,
            request.PageNumber, request.PageSize);
    }
}
