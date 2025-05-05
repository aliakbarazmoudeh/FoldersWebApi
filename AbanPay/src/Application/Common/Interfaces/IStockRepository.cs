namespace AbanPay.Application.Common.Interfaces;

public interface IStockRepository : IGenericRepository<PanelStock>
{
    Task<PanelStock> GetUsdAsync(CancellationToken cancellationToken);
}
