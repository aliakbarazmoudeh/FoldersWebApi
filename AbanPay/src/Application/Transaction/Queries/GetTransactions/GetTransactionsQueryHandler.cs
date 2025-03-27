using AbanPay.Application.Common.DTOs.Transaction;

namespace AbanPay.Application.Transaction.Queries.GetTransactions;

public class GetTransactionsQueryHandler(IApplicationDbContext context, IMapper mapper)
    : IRequestHandler<GetTransactionsQuery, PaginatedList<GetTransactionsQueryDto>>
{
    private readonly IApplicationDbContext _context = context;
    private readonly IMapper _mapper = mapper;

    public async Task<PaginatedList<GetTransactionsQueryDto>> Handle(GetTransactionsQuery request,
        CancellationToken cancellationToken)
    {
        int transactionTotalNumber = await _context.PanelTransactions.CountAsync(cancellationToken);

        List<PanelTransaction> transactions = await _context.PanelTransactions
            .Skip((request.PageNumber - 1) * request.PageSize)
            .Take(request.PageSize)
            .Include(x => x.Account!.PanelProfile)
            .Include(x => x.Product)
            .Include(x => x.Account!.PanelTelegramuser)
            .OrderByDescending(p => p.CreatedAt)
            .ToListAsync(cancellationToken);

        List<GetTransactionsQueryDto> mappedTransactions =
            _mapper.Map<List<GetTransactionsQueryDto>>(transactions);


        return new PaginatedList<GetTransactionsQueryDto>(mappedTransactions, transactionTotalNumber,
            request.PageNumber, request.PageSize);
    }
}
