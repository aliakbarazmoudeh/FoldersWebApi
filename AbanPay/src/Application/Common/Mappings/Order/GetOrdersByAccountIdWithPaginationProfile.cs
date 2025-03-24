using AbanPay.Application.Common.DTOs;
using AbanPay.Application.Order.Queries.GetOrdersByAccountIdWithPagination;


namespace AbanPay.Application.Common.Mappings.Order;

public class GetOrdersByAccountIdWithPaginationProfile : Profile
{
    public GetOrdersByAccountIdWithPaginationProfile()
    {
        CreateMap<PanelProfile, ProfileDto>();
        CreateMap<PanelTelegramuser, TelegramUserDto>();
        CreateMap<PanelAccount, AccountDto>();
        CreateMap<PanelProduct, ProductDto>();

        CreateMap<PanelOrder, GetOrdersIncludeProductDto>()
            .ForMember(dest => dest.FullName,
                opt => opt.MapFrom(src =>
                    src.Account!.PanelProfile != null
                        ? src.Account.PanelProfile!.ProfileName
                        : src.Account.PanelTelegramuser!.Fullname));
    }
}
