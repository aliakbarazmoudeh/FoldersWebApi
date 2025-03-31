using AbanPay.Application.Common.Interfaces;
using AbanPay.Domain.Entities;

namespace AbanPay.Infrastructure.Data.Repository;



public class ReservationRepository(IApplicationDbContext dbContext) : GenericRepository<PanelReservation>(dbContext)
{
    public string Test() => "function worked successfuly";
}
