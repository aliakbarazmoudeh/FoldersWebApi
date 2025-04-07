using AbanPay.Application.Common.DTOs.Account;
using AbanPay.Application.Common.DTOs.Base;

namespace AbanPay.Application.Common.Mappings.Account;

public class AccountDtoProfile : Profile
{
    public AccountDtoProfile()
    {
        CreateMap<PanelAccount, AccountBaseDto>().ForMember(dest => dest.Name, 
            opt => opt.MapFrom(src => string.IsNullOrEmpty(src.Name) ? "Unknown" : src.Name));;
    }
}
