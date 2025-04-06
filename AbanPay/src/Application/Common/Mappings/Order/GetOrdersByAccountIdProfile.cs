using AbanPay.Application.Common.DTOs.Account;
using AbanPay.Application.Common.DTOs.Base;
using AbanPay.Application.Common.DTOs.Order;
using AbanPay.Application.Common.DTOs.Product;

namespace AbanPay.Application.Common.Mappings.Order;

public class GetOrdersByAccountIdProfile : Profile
{
    public GetOrdersByAccountIdProfile()
    {
        CreateMap<PanelProfile, ProfileBaseDto>();
        CreateMap<PanelTelegramuser, TelegramUserBaseDto>();
        CreateMap<PanelAccount, AccountBaseDto>();
        CreateMap<PanelProduct, StockBaseDto>();

        CreateMap<PanelOrder, GetOrdersDto>();
    }
}
