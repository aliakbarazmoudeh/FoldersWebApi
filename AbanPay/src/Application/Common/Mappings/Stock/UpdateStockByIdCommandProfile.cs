using AbanPay.Application.Product.Commands.CreateStock;

namespace AbanPay.Application.Common.Mappings.Stock;

public class UpdateStockByIdCommandProfile : Profile
{
    public UpdateStockByIdCommandProfile()
    {
        CreateMap<CreateStockCommand, PanelStock>()
            .ForMember(dest => dest.UpdatedAt, opt => opt.MapFrom(src => DateTime.Now))
            .ForAllMembers(opt => opt.Condition(src => src != null));
    }
}
