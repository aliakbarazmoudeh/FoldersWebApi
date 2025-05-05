using Microsoft.Extensions.Logging;

namespace AbanPay.Application.Reservation.Commands.UpdateReservationById;

public class UpdateReservationByIdCommandHandler(IApplicationDbContext context, ILogger<UpdateReservationByIdCommandHandler> logger, IMapper mapper)
    : IRequestHandler<UpdateReservationByIdCommand, Result>
{
    private readonly IApplicationDbContext _context = context ?? throw new ArgumentNullException(nameof(context));
    private readonly ILogger<UpdateReservationByIdCommandHandler> _logger = logger ?? throw new ArgumentNullException(nameof(logger));
    private readonly IMapper _mapper = mapper ?? throw new ArgumentNullException(nameof(mapper));

    public async Task<Result> Handle(UpdateReservationByIdCommand request, CancellationToken cancellationToken)
    {
        PanelReservation? reservation =
            await _context.PanelReservations
                .FirstOrDefaultAsync(x => x.Id == request.ReservationId, cancellationToken);

        if (reservation is null)
            return Result.Failure(["there is no reservation with this id"], ResultErrorType.NotFound);

        await using var transaction = await _context.Database.BeginTransactionAsync(cancellationToken);
        try
        {
            reservation = _mapper.Map(request.NewReservation, reservation);
            _context.PanelReservations.Update(reservation);
            await _context.SaveChangesAsync(cancellationToken);
            await transaction.CommitAsync(cancellationToken);
            return Result.Success();
        }
        catch (DbUpdateException ex) // Specific exception for database issues
        {
            await transaction.RollbackAsync(cancellationToken);
            _logger.LogError(ex, "Failed to updating reservation with ID {ReservationId}", request.ReservationId);
            return Result.Failure(["An error occurred while deleting the reservation"], ResultErrorType.DatabaseError);
        }
        catch (OperationCanceledException) // Handle cancellation
        {
            await transaction.RollbackAsync(cancellationToken);
            _logger.LogInformation("Operation to updating reservation with ID {ReservationId} was canceled",
                request.ReservationId);
            return Result.Failure(["Operation was canceled"], ResultErrorType.OperationCanceled);
        }
        catch (Exception ex) // Fallback for unexpected errors
        {
            await transaction.RollbackAsync(cancellationToken);
            _logger.LogError(ex, "An unexpected error occurred while updating reservation with ID {ReservationId}",
                request.ReservationId);
            return Result.Failure(["An unexpected error occurred"], ResultErrorType.InternalServer);
        }
    }
}
