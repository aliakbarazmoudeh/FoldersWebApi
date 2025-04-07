using Microsoft.Extensions.Logging;

namespace AbanPay.Application.Transaction.Commands.DeleteTransactionById;

public class DeleteTransactionByIdCommandHandler(IApplicationDbContext context, ILogger<DeleteTransactionByIdCommandHandler> logger) : IRequestHandler<DeleteTransactionByIdCommand , Result>
{
    private readonly IApplicationDbContext _context = context ?? throw new ArgumentNullException(nameof(context));
    private readonly ILogger<DeleteTransactionByIdCommandHandler> _logger = logger ?? throw new ArgumentNullException(nameof(logger));

    public async Task<Result> Handle(DeleteTransactionByIdCommand request, CancellationToken cancellationToken)
    {
        PanelTransaction? transaction = await _context.PanelTransactions
            .FirstOrDefaultAsync(x=>x.Id == request.TransactionId, cancellationToken);
        
        if (transaction is null)
            return Result.Failure(["Transaction not found with this id"], ResultErrorType.NotFound);
        
        await using var transactionContext = await _context.Database.BeginTransactionAsync(cancellationToken);
        try
        {
            _context.PanelTransactions.Remove(transaction);
            await _context.SaveChangesAsync(cancellationToken);
            await transactionContext.CommitAsync(cancellationToken);
            return Result.Success();
            
        }
        catch (DbUpdateException ex) // Specific exception for database issues
        {
            await transactionContext.RollbackAsync(cancellationToken);
            _logger.LogError(ex, "Failed to delete transaction with ID {TransactionId}", request.TransactionId);
            return Result.Failure(["An error occurred while deleting the reservation"], ResultErrorType.DatabaseError);
        }
        catch (OperationCanceledException) // Handle cancellation
        {
            await transactionContext.RollbackAsync(cancellationToken);
            _logger.LogInformation("Operation to delete transaction with ID {TransactionId} was canceled", request.TransactionId);
            return Result.Failure(["Operation was canceled"], ResultErrorType.OperationCanceled);
        }
        catch (Exception ex) // Fallback for unexpected errors
        {
            await transactionContext.RollbackAsync(cancellationToken);
            _logger.LogError(ex, "An unexpected error occurred while deleting transaction with ID {TransactionId}", request.TransactionId);
            return Result.Failure(["An unexpected error occurred"], ResultErrorType.InternalServer);
        }

    }
}
