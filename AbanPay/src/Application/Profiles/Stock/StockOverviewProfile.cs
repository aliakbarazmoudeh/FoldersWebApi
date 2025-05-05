using AbanPay.Application.DTOs.Stock;

namespace AbanPay.Application.Profiles.Stock;

public class StockOverviewProfile : Profile
{
    public StockOverviewProfile()
    {
        CreateMap<PanelStock, StockOverviewDto>();

    }
}
