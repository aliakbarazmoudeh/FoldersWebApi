using AbanPay.Application.Common.DTOs;
using AbanPay.Application.Order.Queries.GetOrdersByAccountIdWithPagination;

namespace AbanPay.Application.Transaction.Queries.GetTransactionsWithPagination;

public class GetTransactionsWithPaginationQueryHandler(IApplicationDbContext context, IMapper mapper)
    : IRequestHandler<GetTransactionsWithPaginationQuery, PaginatedList<GetTransactionsWithPaginationDto>>
{
    private readonly IApplicationDbContext _context = context;
    private readonly IMapper _mapper = mapper;

    public async Task<PaginatedList<GetTransactionsWithPaginationDto>> Handle(GetTransactionsWithPaginationQuery request,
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

        List<GetTransactionsWithPaginationDto> mappedTransactions =
            _mapper.Map<List<GetTransactionsWithPaginationDto>>(transactions);


        return new PaginatedList<GetTransactionsWithPaginationDto>(mappedTransactions, transactionTotalNumber,
            request.PageNumber, request.PageSize);
    }
}
