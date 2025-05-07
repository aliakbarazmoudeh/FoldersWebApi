using AbanPay.Application.DTOs.Order;

namespace AbanPay.Application.Profiles.Order;

public class GetOrdersProfile : Profile
{
    public GetOrdersProfile()
    {
        CreateMap<PanelOrder, GetOrdersDto>()
            
            .ForMember(dest => dest.FullName,
                opt =>
                    opt.MapFrom(src => src.Account.Name))
            
            .ForMember(dest => dest.Action, opt =>
                opt.MapFrom(src => src.Action.ToString()))
            
            .ForMember(dest => dest.Status, opt =>
                opt.MapFrom(src => src.Status.ToString()));
    }
}
