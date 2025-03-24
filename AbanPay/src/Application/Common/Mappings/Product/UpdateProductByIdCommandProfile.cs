using AbanPay.Application.Common.Mappings.Bank;
using AbanPay.Application.Product.Commands.CreateProduct;

namespace AbanPay.Application.Common.Mappings.Product;

public class UpdateProductByIdCommandProfile : Profile
{
    public UpdateProductByIdCommandProfile()
    {
        CreateMap<CreateProductCommand, PanelProduct>()
            .ForMember(dest => dest.UpdatedAt, opt => opt.MapFrom(src => DateTime.Now))
            .ForAllMembers(opt => opt.Condition(src => src != null));
    }
}
