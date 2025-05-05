using AbanPay.Application.DTOs.Order;

namespace AbanPay.Application.Common.Mappings.Order;

public class GetOrdersByAccountIdProfile : Profile
{
    public GetOrdersByAccountIdProfile()
    {
        CreateMap<PanelProfile, ProfileBaseDto>();
        CreateMap<PanelTelegramuser, TelegramUserBaseDto>();
        CreateMap<PanelAccount, AccountBaseDto>();
        CreateMap<PanelStock, StockBaseDto>();

        CreateMap<PanelOrder, GetOrdersDto>();
    }
}
