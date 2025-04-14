using AbanPay.Application.Common.DTOs.Transaction;

namespace AbanPay.Application.Transaction.Queries.GetTransactionByAccountId;

public class GetTransactionByAccountIdQueryHandler(IApplicationDbContext context, IMapper mapper)
    : IRequestHandler<GetTransactionByAccountIdQuery, PaginatedList<GetTransactionByAccountIdDto>>
{
    private readonly IApplicationDbContext _context = context ?? throw new ArgumentNullException(nameof(context));
    private readonly IMapper _mapper = mapper ?? throw new ArgumentNullException(nameof(mapper));

    public async Task<PaginatedList<GetTransactionByAccountIdDto>> Handle(GetTransactionByAccountIdQuery request,
        CancellationToken cancellationToken)
    {
        
        List<PanelTransaction> accountTransactions = await _context.PanelTransactions
            .OrderByDescending(t => t.CreatedAt)
            .Include(t => t.Stock)
            .Include(t => t.Account)
            .Where(p => p.AccountId == request.AccountId)
            .ToListAsync(cancellationToken);

        int accountTransactionCounts = accountTransactions.Count;
        
        List<GetTransactionByAccountIdDto> mappedAccountTransaction =
            _mapper.Map<List<GetTransactionByAccountIdDto>>(accountTransactions);

        return 
            new PaginatedList<GetTransactionByAccountIdDto>
                (mappedAccountTransaction, accountTransactionCounts, request.PageNumber, request.PageSize);
    }
}
