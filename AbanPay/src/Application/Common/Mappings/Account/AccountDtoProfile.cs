using AbanPay.Application.Common.DTOs.Account;

namespace AbanPay.Application.Common.Mappings.Account;

public class AccountDtoProfile : Profile
{
    public AccountDtoProfile()
    {
        CreateMap<PanelAccount, AccountIncludeProfileDto>();
    }
}
