using AbanPay.Application.DTOs.Order;

namespace AbanPay.Application.Profiles.Order;

public class GetOrdersProfile : Profile
{
    public GetOrdersProfile()
    {
        CreateMap<PanelOrder, GetOrdersDto>()
            .ForMember(dest => dest.FullName,
                opt => opt.MapFrom(src =>
                    src.Account!.PanelProfile != null
                        ? src.Account.PanelProfile!.ProfileName
                        : src.Account.PanelTelegramuser!.Fullname));
    }
}
