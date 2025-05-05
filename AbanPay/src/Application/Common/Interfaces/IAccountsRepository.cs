namespace AbanPay.Application.Common.Interfaces;

public interface IAccountsRepository : IGenericRepository<PanelAccount>
{
    public Task<List<PanelAccount>> GetInventoriesWithWalletsAsync();
    public Task<List<PanelAccount>> GetDebitUsersWithWalletsAsync();
    public Task<List<PanelAccount>> GetCreditUsersWithWalletsAsync();
}
