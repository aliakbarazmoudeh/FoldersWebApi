using AbanPay.Application.DTOs.Base;

namespace AbanPay.Application.Profiles.Order;

public class UpdateOrderProfile : Profile
{
    public UpdateOrderProfile()
    {
        CreateMap<OrderBaseDto, PanelOrder>()
            .ForAllMembers(opts => opts.Condition((src, dest, srcMember) => srcMember != null));
    }
}
