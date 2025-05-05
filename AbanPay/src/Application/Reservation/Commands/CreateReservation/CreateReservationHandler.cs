using Microsoft.Extensions.Logging;

namespace AbanPay.Application.Reservation.Commands.CreateReservation;

public class CreateReservationHandler(
    IReservationRepository reservationRepository,
    IStockRepository stockRepository,
    IOrderRepository orderRepository,
    IApplicationDbContext context,
    IMapper mapper,
    ILogger<CreateReservationHandler> logger)
    : IRequestHandler<CreateReservationCommand, Result>
{
    private readonly IReservationRepository _reservationRepository =
        reservationRepository ?? throw new ArgumentNullException(nameof(reservationRepository));

    private readonly IStockRepository _stockRepository = stockRepository ?? throw new ArgumentNullException(nameof(stockRepository));
    private readonly IOrderRepository _orderRepository = orderRepository ?? throw new ArgumentNullException(nameof(orderRepository));
    private readonly IApplicationDbContext _context = context;
    private readonly IMapper _mapper = mapper ?? throw new ArgumentNullException(nameof(mapper));

    private readonly ILogger<CreateReservationHandler> _logger =
        logger ?? throw new ArgumentNullException(nameof(logger));

    public async Task<Result> Handle(CreateReservationCommand request, CancellationToken cancellationToken)
    {
        bool hasReservationOnDate =
            await _reservationRepository.HasReservationOnDate(request.Date, request.SessionId, cancellationToken);

        if (hasReservationOnDate)
            return Result.Failure(["Selected Date and time is already reserved."], ResultErrorType.BadRequest);

        PanelReservation reservation = _mapper.Map<PanelReservation>(request);
        
        PanelStock stock = await _stockRepository.GetUsdAsync(cancellationToken);
        
        PanelOrder reservationOrder = PanelOrder.CreateNewReservationOrder(request.AccountId);
        
        int reservationOrderAmount = 10, reservationOrderFee = 0;
        
        reservationOrder.SetStockInformation(reservationOrderAmount, reservationOrderFee, stock);
        
        PanelReservation newReservation = reservation.CreateNewReservation();

        await using var transaction = await _context.Database.BeginTransactionAsync(cancellationToken);
        try
        {
            await _context.PanelOrders.AddAsync(reservationOrder, cancellationToken);
            await _context.SaveChangesAsync(cancellationToken);
            
            newReservation.SetOrderId(reservationOrder.Id);
            await _context.PanelReservations.AddAsync(newReservation, cancellationToken);
            await _context.SaveChangesAsync(cancellationToken);
            
            await transaction.CommitAsync(cancellationToken);
            return Result.Success();
        }
        catch (DbUpdateException ex) // Specific exception for database issues
        {
            await transaction.RollbackAsync(cancellationToken);
            _logger.LogError(ex, "Failed to create Reservation with ID ");
            return Result.Failure(["An error occurred while creating the reservation"], ResultErrorType.DatabaseError);
        }
        catch (OperationCanceledException) // Handle cancellation
        {
            await transaction.RollbackAsync(cancellationToken);
            _logger.LogInformation("Operation to delete Reservation was canceled");
            return Result.Failure(["Operation was canceled"], ResultErrorType.OperationCanceled);
        }
        catch (Exception ex) // Fallback for unexpected errors
        {
            await transaction.RollbackAsync(cancellationToken);
            _logger.LogError(ex, "An unexpected error occurred while creating Reservation");
            return Result.Failure(["An unexpected error occurred"], ResultErrorType.InternalServer);
        }
    }
}
