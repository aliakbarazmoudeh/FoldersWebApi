using AbanPay.Application.Common.Interfaces;
using AbanPay.Domain.Entities;

namespace AbanPay.Infrastructure.Data.Repository;

public class OrderRepository(IApplicationDbContext dbContext) : GenericRepository<PanelOrder>(dbContext), IOrderRepository
{
    private readonly IApplicationDbContext _context = dbContext ?? throw new ArgumentNullException(nameof(dbContext));
}
