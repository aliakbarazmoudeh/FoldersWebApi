using Microsoft.Extensions.Logging;

namespace AbanPay.Application.Reservation.Queries.GetClosedDates;

public class GetClosedDatesQueryHandler(IApplicationDbContext context, ILogger<GetClosedDatesQueryHandler> logger) : IRequestHandler<GetClosedDatesQuery, Result<List<PanelOffdate>>>
{
    private readonly IApplicationDbContext _context = context ?? throw new ArgumentNullException(nameof(context));
    private readonly ILogger<GetClosedDatesQueryHandler> _logger = logger ?? throw new ArgumentNullException(nameof(logger));

    public async Task<Result<List<PanelOffdate>>> Handle(GetClosedDatesQuery request, CancellationToken cancellationToken)
    {
        try
        {
            List<PanelOffdate> closedDates = await _context.PanelOffdates.ToListAsync(cancellationToken);
            return Result<List<PanelOffdate>>.Success(closedDates);
        }
        catch (OperationCanceledException) // Handle cancellation
        {
            _logger.LogInformation("Operation to get closed dates was canceled");
            return Result<List<PanelOffdate>>.Failure(["Operation was canceled"], ResultErrorType.OperationCanceled);
        }
        catch (Exception ex) // Fallback for unexpected errors
        {
            _logger.LogError(ex, "An unexpected error occurred while getting closed dates");
            return Result<List<PanelOffdate>>.Failure(["An unexpected error occurred"], ResultErrorType.InternalServer);
        }

    }
}
