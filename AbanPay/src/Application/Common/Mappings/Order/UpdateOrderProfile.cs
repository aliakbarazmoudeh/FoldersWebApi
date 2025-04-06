using AbanPay.Application.Common.DTOs.Base;

namespace AbanPay.Application.Common.Mappings.Order;

public class UpdateOrderProfile : Profile
{
    public UpdateOrderProfile()
    {
        CreateMap<OrderBaseDto, PanelOrder>()
            .ForAllMembers(opts => opts.Condition((src, dest, srcMember) => srcMember != null));
    }
}
