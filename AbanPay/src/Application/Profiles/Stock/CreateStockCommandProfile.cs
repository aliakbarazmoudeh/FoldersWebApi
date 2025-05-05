using AbanPay.Application.Product.Commands.CreateStock;

namespace AbanPay.Application.Profiles.Stock;

public class CreateStockCommandProfile : Profile
{
    public CreateStockCommandProfile()
    {
        CreateMap<CreateStockCommand, PanelStock>()
            .ForMember(dest => dest.CreatedAt, opt => opt.MapFrom(src => DateTime.Now));
        
    }
}
