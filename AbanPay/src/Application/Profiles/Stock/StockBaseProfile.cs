using AbanPay.Application.DTOs.Base;

namespace AbanPay.Application.Profiles.Stock;

public class StockBaseProfile : Profile
{
    public StockBaseProfile()
    {
        CreateMap<PanelStock, StockBaseDto>();
    }
}
