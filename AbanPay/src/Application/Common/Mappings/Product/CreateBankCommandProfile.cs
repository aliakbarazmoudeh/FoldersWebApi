using AbanPay.Application.Product.Commands.CreateProduct;

namespace AbanPay.Application.Common.Mappings.Product;

public class CreateBankCommandProfile : Profile
{
    CreateBankCommandProfile()
    {
        CreateMap<CreateProductCommand, PanelProduct>()
            .ForMember(dest => dest.CreatedAt, opt => opt.MapFrom(src => DateTime.Now));
        
    }
}
