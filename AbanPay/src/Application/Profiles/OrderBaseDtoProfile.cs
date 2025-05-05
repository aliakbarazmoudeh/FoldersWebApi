using AbanPay.Application.DTOs.Base;
using AbanPay.Domain.Enums;

namespace AbanPay.Application.Profiles;

public class OrderBaseDtoProfile : Profile
{
    public OrderBaseDtoProfile()
    {
        CreateMap<PanelOrder, OrderBaseDto>()
            .ForMember(dest => dest.Status,
                opt => opt.MapFrom(src => (OrderStatus)src.Status));
                        ;
    }
}
    
