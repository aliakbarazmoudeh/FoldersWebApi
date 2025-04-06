using AbanPay.Application.Common.Enums;

namespace AbanPay.Application.Transaction.Queries.GetTransactionById;

public class GetTransactionByIdQueryHandler(IApplicationDbContext context)
    : IRequestHandler<GetTransactionByIdQuery, Result<PanelTransaction?>>
{
    private readonly IApplicationDbContext _context = context ?? throw new ArgumentNullException(nameof(context));


    public async Task<Result<PanelTransaction?>> Handle(GetTransactionByIdQuery request, CancellationToken cancellationToken)
    {
        PanelTransaction? transaction = await _context.PanelTransactions
            .FirstOrDefaultAsync(p => p.Id == request.TransactionId, cancellationToken);

        if (transaction is null)
            return Result<PanelTransaction?>.Failure(["No transaction found with this ID"], ResultErrorType.NotFound);
        
        return Result<PanelTransaction?>.Success(transaction);
    }
}
