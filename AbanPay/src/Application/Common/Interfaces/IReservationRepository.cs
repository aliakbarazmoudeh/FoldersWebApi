using Microsoft.EntityFrameworkCore.Infrastructure;

namespace AbanPay.Application.Common.Interfaces;

public interface IReservationRepository : IGenericRepository<PanelReservation>
{
    DatabaseFacade Database { get; }
    Task<bool> HasReservationOnDate(DateOnly date, int sessionId, CancellationToken cancellationToken);

    Task<List<PanelOffdate>> GetOffDatesAsync(CancellationToken cancellationToken);

    Task<List<PanelOffdate>> GetOffSessionsByDayAsync(DateOnly date, CancellationToken cancellationToken);
}
