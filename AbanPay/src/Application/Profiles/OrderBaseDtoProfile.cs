using AbanPay.Application.DTOs.Base;
using AbanPay.Domain.Enums;
using Microsoft.AspNetCore.Http.Features;

namespace AbanPay.Application.Profiles;

public class OrderBaseDtoProfile : Profile
{
    public OrderBaseDtoProfile()
    {
        CreateMap<PanelOrder, OrderBaseDto>();
    }
}
    
