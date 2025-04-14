using AbanPay.Application.Common.Enums;

namespace AbanPay.Application.Transaction.Queries.GetTransactionById;

public class GetTransactionByIdQueryHandler(IApplicationDbContext context,IMapper mapper)
    : IRequestHandler<GetTransactionByIdQuery, Result<GetTransactionByIdDto?>>
{
    private readonly IApplicationDbContext _context = context ?? throw new ArgumentNullException(nameof(context));
    private readonly IMapper _mapper = mapper ?? throw new ArgumentNullException(nameof(mapper));


    public async Task<Result<GetTransactionByIdDto?>> Handle(GetTransactionByIdQuery request, CancellationToken cancellationToken)
    {
        PanelTransaction? transaction = await _context.PanelTransactions
            .Include(transaction => transaction.Account)
            .Include(transaction => transaction.Stock)
            .FirstOrDefaultAsync(p => p.Id == request.TransactionId, cancellationToken);
        
        
        if (transaction is null)
            return Result<GetTransactionByIdDto?>.Failure(["No transaction found with this ID"], ResultErrorType.NotFound);
        
        GetTransactionByIdDto mappedTransaction = _mapper.Map<GetTransactionByIdDto>(transaction);
        
        return Result<GetTransactionByIdDto?>.Success(mappedTransaction);
    }
}
