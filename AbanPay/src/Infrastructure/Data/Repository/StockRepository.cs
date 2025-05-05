using AbanPay.Application.Common.Interfaces;
using AbanPay.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace AbanPay.Infrastructure.Data.Repository;

public class StockRepository(IApplicationDbContext dbContext) : GenericRepository<PanelStock>(dbContext), IStockRepository
{
    private readonly IApplicationDbContext _context = dbContext ?? throw new ArgumentNullException(nameof(dbContext));

    public async Task<PanelStock> GetUsdAsync(CancellationToken cancellationToken) =>
        await _context.PanelStocks.FirstAsync(stock => stock.Id == 42, cancellationToken: cancellationToken);
}
