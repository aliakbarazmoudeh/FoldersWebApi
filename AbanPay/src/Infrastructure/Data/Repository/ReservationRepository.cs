using AbanPay.Application.Common.Interfaces;
using AbanPay.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;

namespace AbanPay.Infrastructure.Data.Repository;

public class ReservationRepository(IApplicationDbContext context)
    : GenericRepository<PanelReservation>(context), IReservationRepository
{
    private readonly IApplicationDbContext _context = context ?? throw new ArgumentNullException(nameof(context));
    public DatabaseFacade Database => _context.Database;

    public async Task<bool> HasReservationOnDate(DateOnly date, int sessionId, CancellationToken cancellationToken)
    {
        return await _context
            .PanelReservations
            .AnyAsync(reservation => reservation.Date == date && reservation.SessionId == sessionId,
                cancellationToken: cancellationToken);
    }

    public Task<List<PanelOffdate>> GetOffDatesAsync(CancellationToken cancellationToken)
    {
        return _context.PanelOffdates.Where(dates => dates.SessionId == null).ToListAsync(cancellationToken);
    }

    public Task<List<PanelOffdate>> GetOffSessionsByDayAsync(DateOnly date, CancellationToken cancellationToken)
    {
        return _context.PanelOffdates
            .Where(offDate=> offDate.Date == date)
            .Include(offDate => offDate.Session)
            .ToListAsync(cancellationToken);
    }

    private async Task<PanelStock> GetUsdStockInformation()
    {
        int usdStockId = 42;
        return await _context.PanelStocks.FirstAsync(stock => stock.Id == usdStockId);
    }

    public new Task<PanelReservation?> AddAsync(PanelReservation entity, CancellationToken cancellationToken = default)
    {
        throw new NotImplementedException();
    }
}
