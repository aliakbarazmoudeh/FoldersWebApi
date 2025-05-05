using AbanPay.Application.Common.Interfaces;
using AbanPay.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace AbanPay.Infrastructure.Data.Repository;

public class AccountRepository(IApplicationDbContext dbContext) : GenericRepository<PanelAccount>(dbContext) , IAccountsRepository
{
    private readonly IApplicationDbContext _dbContext = dbContext??throw new ArgumentNullException(nameof(dbContext));

    public async Task<List<PanelAccount>> GetInventoriesWithWalletsAsync() =>
        await _dbContext.PanelAccounts
            .Where(account => account.Code != null)
            .Include(account => account.PanelWallets)
            .ThenInclude(wallet => wallet.Stock)
            .ToListAsync();
    
    public async Task<List<PanelAccount>> GetDebitUsersWithWalletsAsync() =>
        await _dbContext.PanelAccounts
        .Where(account => account.Code == null)
        .Include(account => account.PanelWallets)
        .ThenInclude(wallet => wallet.Stock)
        .Select(account => new PanelAccount  
        {
            Id = account.Id,
            Name = account.Name,
            Code = account.Code,
            Ban = account.Ban,
            Rank = account.Rank,
            CreatedAt = account.CreatedAt,
            UpdatedAt = account.UpdatedAt,
            ReferredById = account.ReferredById,
            PanelWallets = account.PanelWallets.Where(wallet => wallet.Balance < 0).ToList(),
        })
        .Where(account => account.PanelWallets.Any())
        .ToListAsync(); 
    
    
    public async Task<List<PanelAccount>> GetCreditUsersWithWalletsAsync() =>
        await _dbContext.PanelAccounts
            .Where(account => account.Code == null)
            .Include(account => account.PanelWallets)
            .ThenInclude(wallet => wallet.Stock)
            .Select(account => new PanelAccount  
            {
                Id = account.Id,
                Name = account.Name,
                Code = account.Code,
                Ban = account.Ban,
                Rank = account.Rank,
                CreatedAt = account.CreatedAt,
                UpdatedAt = account.UpdatedAt,
                ReferredById = account.ReferredById,
                PanelWallets = account.PanelWallets.Where(wallet => wallet.Balance > 0).ToList(),
            })
            .Where(account => account.PanelWallets.Any())
            .ToListAsync();
}
