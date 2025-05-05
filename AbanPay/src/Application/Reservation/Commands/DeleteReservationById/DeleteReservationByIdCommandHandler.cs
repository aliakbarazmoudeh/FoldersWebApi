using Microsoft.Extensions.Logging;

namespace AbanPay.Application.Reservation.Commands.DeleteReservationById;

public class DeleteReservationByIdCommandHandler(IApplicationDbContext context, ILogger<DeleteReservationByIdCommandHandler> logger) : IRequestHandler<DeleteReservationByIdCommand, Result>
{
    private readonly IApplicationDbContext _context = context ?? throw new ArgumentNullException(nameof(context));
    private readonly ILogger<DeleteReservationByIdCommandHandler> _logger = logger ?? throw new ArgumentNullException(nameof(logger));

    public async Task<Result> Handle(DeleteReservationByIdCommand request, CancellationToken cancellationToken)
    {
        PanelReservation? reservation = await _context.PanelReservations
            .FirstOrDefaultAsync(p => p.Id == request.ReservationId,cancellationToken);
        
        if (reservation is null)
            return Result.Failure(["there is no reservations with this id"], ResultErrorType.NotFound);
        
        await using var transaction = await _context.Database.BeginTransactionAsync(cancellationToken);
        
        try
        {
            _context.PanelReservations.Remove(reservation);
            await _context.SaveChangesAsync(cancellationToken);
            await transaction.CommitAsync(cancellationToken);
            return Result.Success();
        }
        catch (DbUpdateException ex) // Specific exception for database issues
        {
            await transaction.RollbackAsync(cancellationToken);
            _logger.LogError(ex, "Failed to delete reservation with ID {ReservationId}", request.ReservationId);
            return Result.Failure(["An error occurred while deleting the reservation"], ResultErrorType.DatabaseError);
        }
        catch (OperationCanceledException) // Handle cancellation
        {
            await transaction.RollbackAsync(cancellationToken);
            _logger.LogInformation("Operation to delete reservation with ID {ReservationId} was canceled", request.ReservationId);
            return Result.Failure(["Operation was canceled"], ResultErrorType.OperationCanceled);
        }
        catch (Exception ex) // Fallback for unexpected errors
        {
            await transaction.RollbackAsync(cancellationToken);
            _logger.LogError(ex, "An unexpected error occurred while deleting reservation with ID {ReservationId}", request.ReservationId);
            return Result.Failure(["An unexpected error occurred"], ResultErrorType.InternalServer);
        }
    }
}
